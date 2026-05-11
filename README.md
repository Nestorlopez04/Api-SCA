# Envío de Correos SCA

Sistema de generación y envío de reportes CSV por correo electrónico a partir de datos de **MySQL** y **SAP Business One** expuesto mediante una **API SAP**.

---

## Tabla de contenido

- [1. Objetivo](#1-objetivo)
- [2. Arquitectura general](#2-arquitectura-general)
- [3. Componentes de la solución](#3-componentes-de-la-solución)
- [4. Flujo funcional](#4-flujo-funcional)
- [5. Reglas de negocio por rol](#5-reglas-de-negocio-por-rol)
- [6. Proyecto 1: EnvioCorreos\_SCA](#6-proyecto-1-enviocorreos_sca)
- [7. Proyecto 2: API SAP](#7-proyecto-2-api-sap)
- [8. Modelos principales](#8-modelos-principales)
- [9. Consultas principales](#9-consultas-principales)
- [10. Generación de CSV](#10-generación-de-csv)
- [11. Envío de correos](#12-envío-de-correos)
- [12. Configuración](#13-configuración)

---

## 1. Objetivo

Este proyecto automatiza el envío de correos con reportes CSV adjuntos de pendientes y pedidos.

Los datos para crear el csv los toma de 2 consultas

- **MySQL**: cotizaciones pendientes.
- **SAP Business One / HANA**: destinatarios, pedidos y fabricantes por artículo.

El sistema toma los datos, los cruza, aplica reglas por tipo de usuario y envía correos con archivos adjuntos.

---

## 2. Arquitectura general

```
MySQL
  │
  ▼
EnvioCorreos_SCA (.NET Framework Console App)
  ├──► API SAP
  │       └──► SAP Business One / HANA
  │
  ├──► Archivos CSV
  │
  └──► SMTP / Correo
```

## 3. Componentes de la solución

La solución está dividida en dos partes.

A. EnvioCorreos_SCA

Aplicación principal de consola que:

consulta MySQL
consume la API SAP
consolida información
aplica reglas por rol
genera CSV
envía correos
B. API SAP

API HTTP que:

se conecta a SAP Business One por DI API
ejecuta consultas en SAP HANA
devuelve datos JSON consumibles por EnvioCorreos_SCA

## 4. Flujo funcional

1. El ejecutable consulta MySQL.
2. El ejecutable consume la API SAP.
3. Obtiene:
  - destinatarios
  - pedidos
  - fabricantes
4. Cruza fabricantes por artículo.
5. Recorre destinatarios.
6. Filtra datos según el rol.
7. Genera dos CSV:
  - pendientes
  - pedidos
8. Envía correo con adjuntos.
9. Registra todo en logs.

## 5. Reglas de negocio por rol

La lógica actual se basa en el campo "position".

position = 1 → VENDEDOR

Recibe solo lo suyo.

Filtros:

pendientes MySQL por SlpCode
pedidos SAP por SlpCode


position = 3 → SUPER USUARIO

Recibe todo lo de su sucursal.

Filtros:

pendientes MySQL por WhsCode
pedidos SAP por Almacen
la sucursal se obtiene desde Branch del destinatario SAP y puede requerir mapeo como QRO = Queretaro


position = 14 → GERENTE GENERAL

Recibe todo de todos.

Filtros:

sin filtro por sucursal
sin filtro por vendedor

## 6. Proyecto 1: EnvioCorreos_SCA "ejecutable"

### Tecnologías usadas

- .NET Framework
- MySql.Data
- Newtonsoft.Json
- System.Net.Mail
- App.config

Estructura lógica

En Program.cs esta todo el codigo principal.

### MySqlConnectionHelper

Encargado de abrir la conexión a MySQL.

### MySqlQueryService

Encargado de ejecutar la consulta MySQL y mapear resultados a CotizacionMySqlDto.

### SapApiClient

Encargado de consumir la API SAP.

Métodos principales:
- ObtenerDestinatarios
- ObtenerOfertasConPedido
- ObtenerFabricantesArticulos

### CsvService

Encargado de generar los archivos CSV.

Métodos principales:

- GenerarCsvPendientes
- GenerarCsvPedidos

### EmailService

Encargado del envío SMTP.

### FileLogger

Encargado de escribir logs.

## 7. Proyecto 2: API SAP

### Tecnologías usadas

- ASP.NET Core Web API
- SAP DI API (SAPbobsCOM)
- IIS
- SAP Business One / HANA

## Controllers principales

- DestinatariosController
- OfertasConPedidoController
- FabricantesController

## 8. Modelos principales
### CotizacionMySqlDto

Representa una fila obtenida desde MySQL.

Campos relevantes:

- Nombre
- Codigo
- NumCotizacion
- NumArticulo
- NumParte
- Fabricante
- Descripcion
- Cantidad
- Precio
- Moneda
- Fecha
- Estatus
- NombreVendedor
- SlpCode
- WhsCode
- Series

### OfertaConPedidoSapDto

Representa una línea de pedido obtenida desde SAP.

Campos relevantes:

- Nombre
- Codigo
- NumCotizacion
- NumArticulo
- NumParte
- Fabricante
- Descripcion
- Cantidad
- Precio
- Moneda
- Fecha
- NombreVendedor
- NumOrdenVenta
- FechaOrdenVenta
- EstatusLineaOV
- SlpCode
- Almacen

### DestinatarioSapDto

Representa un destinatario SAP.

Campos:

- SlpCode
- SlpName
- Position
- Email
- Branch

### FabricanteArticuloDto

Representa la relación:

- NumArticulo
- Fabricante

## 9. Consultas principales

Consulta MySQL

```
select 
    t0.dscardname as "Nombre",
    t0.fnidcardcode as "Codigo",
    t0.idtdticket as "NumCotizacion",
    t1.dsitemcode as "NumArticulo",
    t1.partnum as "NumParte",
    t1.dsitemname as "Descripcion",
    t1.ddquantity as "Cantidad",
    t1.ddprice as "Precio",
    t0.currency as "Moneda",
    t0.dddatecreated as "Fecha",
    t3.dsname as "Estatus",
    t2.dsnombrecom as "NombreVendedor",
    t2.dsslpCode as "SlpCode",
    t2.whscode as "WhsCode",
    t2.series as "Series"
from tdosales t0
inner join tdlineosales t1 on t0.idtdticket = t1.fnidticket
inner join tcuser t2 on t0.fnidusercreator = t2.idtcuser
inner join tcstatus t3 on t0.fnidstatus = t3.idtcstatus
where t0.dddatecreated >= DATE_FORMAT(CURDATE(), '%Y-%m-01')
  and t0.dddatecreated <= CURDATE()
  and t0.dsdocnumsap is null
  and (t0.dddeclinado is null or t0.dddeclinado <> 1);
```
Consulta API SAP

```
SELECT 

T0."CardName" as "Nombre", 
T0."CardCode" as "Codigo", 
SUBSTR_AFTER(T0."U_webref", '|') as "Num. Cotizacion", 
T1."ItemCode" as "Num. Articulo", 
T3."U_Numero_Parte"as "Num. Parte", 
T7."FirmName" as "Fabricante",
T1."Dscription" as "Descripcion", 
T1."OpenInvQty" as "Cantidad Pendiente", 
T1."Price" as "Precio", 
T1."Currency" as "Moneda",
TO_DATE(SUBSTRING(SUBSTR_AFTER(T0."U_webref", '-'),1,6),'DDMMYY') as "Fecha", 
T2."SlpName" as "Nombre Vendedor", 
T0."DocNum" as "Num. Orden de venta", 
T0."DocDate" as "Fecha Orden de venta", 
MAP(T0."CANCELED",'Y','Cancelado',
MAP(T1."LineStatus",'O','Abierto','Cerrado')) as "Estatus Linea OV",
T2."SlpCode", 
T1."WhsCode" AS "Almacen"
/* ,T0."Series" */

FROM ORDR T0
INNER JOIN RDR1 T1 ON T0."DocEntry" = T1."DocEntry" 
INNER JOIN OSLP T2 ON T0."SlpCode" = T2."SlpCode" 
INNER JOIN OITM T3 ON T1."ItemCode" = T3."ItemCode"
LEFT JOIN OMRC T7 ON T7."FirmCode" = T3."FirmCode"

WHERE (T0."DocDate" >='20260401') and T0."U_webref" IS NOT NULL
AND T0."DocStatus" NOT IN ('C')
AND T0."CANCELED" NOT IN ('Y','C')

ORDER BY T0."DocDate" ASC, T0."CreateTS" ASC, T1."LineNum" ASC
```
## 10. Generación de CSV

Se generan dos archivos por destinatario como mencionamos anteriormente, estos utilizan un separados el cual es ";":

pendientes.csv
pedidos.csv

El nombre del archivo depende del rol de la persona, por ejemplo:

### Vendedor
Incluye:
- cargo
- SlpCode
- sucursal
- fecha

Y el nombre del archivo se veria asi

VENDEDOR_46_QRO_20260424_pendientes.csv

### Super usuario

Incluye:

- cargo
- sucursal
- fecha

Su correo deberia llegar asi

SUPER_USUARIO_MERIDA_20260424_pedidos.csv

### Gerente general

Incluye:

- cargo
- TODAS
- fecha

La sucursal de este dice todas porque no aplica el filtro de sucursal ya que recibe todo.

Su csv se deberia ver asi:

GERENTE_GENERAL_TODAS_20260424_pedidos.csv

## 11. Envío de correos

El envío se realiza por SMTP.

Datos configurables desde app.config
- host
- puerto
- usuario
- contraseña
- SSL

El cuerpo del correo se contruye desde app.config en HTML

## 12. Configuración

Claves principales del ejecutable (App.config)

- MySqlConnectionString
- MySqlQuery
- SapApiBaseUrl
- SapApiDestinatariosEndpoint
- SapApiOfertasConPedidoEndpoint
- SapApiFabricantesEndpoint
- RutaLogs
- RutaArchivosTemp
- SmtpHost
- SmtpPort
- SmtpUser
- SmtpPass
- SmtpEnableSsl

### Configuración de la API SAP

La API SAP necesita:

- servidor SAP/HANA
- compañía
- usuario SAP
- contraseña SAP
- usuario DB
- contraseña DB
- tipo de servidor DB


