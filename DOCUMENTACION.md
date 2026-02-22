# 📘 DOCUMENTACIÓN COMPLETA DEL PROYECTO
## **Procesador de Archivos XML**

---

## 🎯 DESCRIPCIÓN GENERAL

Aplicación de escritorio Windows Forms (.NET 8) para el procesamiento completo de archivos XML. Permite crear, abrir, editar, guardar, renombrar y eliminar archivos XML, así como gestionar registros individuales. Incluye visualización dual: jerárquica (TreeView) y tabular (DataGridView).

**Características principales:**
- ✅ Operaciones CRUD completas sobre archivos XML
- ✅ Visualización dual (árbol jerárquico + tabla editable)
- ✅ Validación de cambios sin guardar
- ✅ Soporte para archivos XML estructurados

---

## 🖥️ INTERFAZ DE USUARIO

### **Componentes Principales:**

#### 1. **Panel Superior (panelTop)**
Contiene todos los controles de operación:
- 7 botones funcionales
- Etiqueta informativa de ruta del archivo actual

#### 2. **Panel Izquierdo - TreeView (treeViewXml)**
- Muestra estructura jerárquica del XML
- Visualización tipo árbol de nodos expandibles
- Actualización automática al modificar datos

#### 3. **Panel Derecho - DataGridView (dataGridViewXml)**
- Tabla editable con datos del XML
- Permite manipulación directa de registros
- Soporte para agregar, editar y eliminar filas

---

## 🔘 BOTONES Y SUS FUNCIONALIDADES

### **1. 📂 BOTÓN ABRIR**

**Método asociado:**
```csharp
private void btnAbrir_Click(object sender, EventArgs e)
```

**Estado inicial:** Habilitado  
**Atajo sugerido:** Ctrl+O

**Función:** Abre archivos XML existentes desde el disco

**Flujo de ejecución:**
1. Verifica si hay cambios sin guardar
2. Si hay cambios → Llama a `ConfirmarCambiosSinGuardar()`
3. Si usuario cancela → Termina ejecución
4. Muestra diálogo `OpenFileDialog` con filtro para archivos .xml
5. Si usuario selecciona archivo → Llama a `CargarArchivoXml(rutaArchivo)`

**Métodos relacionados:**
- `ConfirmarCambiosSinGuardar()` - Valida cambios pendientes
- `CargarArchivoXml(string)` - Carga y procesa el XML

**Posibles errores capturados:**
- Archivo corrupto o XML mal formado
- Archivo no encontrado
- Permisos de lectura denegados

---

### **2. 📄 BOTÓN NUEVO**

**Método asociado:**
```csharp
private void btnNuevo_Click(object sender, EventArgs e)
```

**Estado inicial:** Habilitado  
**Atajo sugerido:** Ctrl+N

**Función:** Crea un nuevo archivo XML desde cero con estructura personalizada

**Flujo de ejecución:**
1. Verifica cambios sin guardar
2. Crea formulario modal con los siguientes campos:
   - **TextBox "Nombre del elemento raíz":** Valor por defecto "Datos"
   - **TextBox "Columnas":** Valor por defecto "ID,Nombre,Valor"
   - **Button "Crear":** DialogResult.OK
   - **Button "Cancelar":** DialogResult.Cancel
3. Si usuario hace clic en "Crear" → Llama a `CrearNuevoArchivoXml(nombreRaiz, columnas)`

**Métodos relacionados:**
- `CrearNuevoArchivoXml(string, string)` - Genera estructura XML vacía
- `ActualizarEstadoBotones()` - Actualiza estado de interfaz

**Validaciones:**
- Al menos una columna debe ser especificada
- Nombres de columnas se limpian automáticamente (Trim)

---

### **3. ✏️ BOTÓN EDITAR**

**Método asociado:**
```csharp
private void btnEditar_Click(object sender, EventArgs e)
```

**Estado inicial:** Deshabilitado  
**Habilitado cuando:** Hay archivo abierto o creado

**Función:** Activa modo de edición en el DataGridView

**Flujo de ejecución:**
1. Valida que exista DataSource en el DataGridView
2. Establece `dataGridViewXml.ReadOnly = false`
3. Establece `dataGridViewXml.AllowUserToAddRows = true`
4. Muestra MessageBox informativo

**Comportamiento:**
- ✅ Permite editar celdas existentes
- ✅ Permite agregar nuevas filas
- ✅ Permite seleccionar múltiples filas
- ✅ Los cambios se detectan automáticamente vía evento `CellValueChanged`

**Nota importante:** Este botón NO guarda automáticamente, solo habilita la edición

---

### **4. 🗑️ BOTÓN ELIMINAR ARCHIVO**

**Método asociado:**
```csharp
private void btnEliminarArchivo_Click(object sender, EventArgs e)
```

**Estado inicial:** Deshabilitado  
**Habilitado cuando:** Hay archivo guardado en disco (`rutaArchivoActual != null`)

**Función:** Elimina el archivo XML completo del disco permanentemente

**Flujo de ejecución:**
1. Valida que `rutaArchivoActual` no sea null o empty
2. Muestra MessageBox de confirmación con `MessageBoxIcon.Warning`
   - Muestra la ruta completa del archivo
   - Botones: Sí/No
3. Si usuario confirma → Ejecuta `File.Delete(rutaArchivoActual)`
4. Muestra mensaje de éxito
5. Llama a `LimpiarInterfaz()`

**Métodos relacionados:**
- `LimpiarInterfaz()` - Resetea todos los controles

**Manejo de errores:**
- Archivo en uso por otra aplicación
- Permisos de escritura denegados
- Archivo protegido del sistema

**⚠️ ADVERTENCIA:** Esta operación es irreversible

---

### **5. 🏷️ BOTÓN RENOMBRAR**

**Método asociado:**
```csharp
private void btnRenombrar_Click(object sender, EventArgs e)
```

**Estado inicial:** Deshabilitado  
**Habilitado cuando:** Hay archivo guardado en disco

**Función:** Cambia el nombre del archivo en el sistema de archivos

**Flujo de ejecución:**
1. Valida existencia de `rutaArchivoActual`
2. Extrae nombre actual sin extensión: `Path.GetFileNameWithoutExtension()`
3. Extrae directorio actual: `Path.GetDirectoryName()`
4. Crea formulario modal con:
   - TextBox pre-llenado con nombre actual
   - Botón "Renombrar"
   - Botón "Cancelar"
5. Si usuario confirma:
   - Valida que nuevo nombre no esté vacío
   - Construye nueva ruta: `Path.Combine(directorio, nuevoNombre + ".xml")`
   - Ejecuta `File.Move(rutaActual, nuevaRuta)`
   - Actualiza `rutaArchivoActual` con nueva ruta
   - Actualiza `lblRutaArchivo.Text`

**Nota:** Solo cambia el nombre del archivo, NO el contenido XML interno

**Validaciones:**
- Nombre no vacío
- Extensión .xml se agrega automáticamente
- Evita sobreescritura (File.Move lanza excepción si ya existe)

---

### **6. 💾 BOTÓN GUARDAR**

**Método asociado:**
```csharp
private void btnGuardar_Click(object sender, EventArgs e)
```

**Estado inicial:** Deshabilitado  
**Habilitado cuando:** `archivoModificado == true` o hay archivo abierto

**Función:** Persiste cambios del DataTable al archivo XML en disco

**Flujo de ejecución:**
```csharp
if (rutaArchivoActual == null)
    GuardarComo();  // Archivo nuevo, solicita ubicación
else
    GuardarArchivo();  // Archivo existente, sobrescribe
```

**Métodos relacionados:**

#### **GuardarComo()**
- Muestra `SaveFileDialog` con filtro .xml
- Usuario selecciona nombre y ubicación
- Asigna ruta a `rutaArchivoActual`
- Llama a `GuardarArchivo()`

#### **GuardarArchivo()**
Proceso de serialización XML:
1. Valida que `dataTableXml` no sea null
2. Crea `XDocument` con declaración UTF-8
3. Crea elemento raíz `<Datos>`
4. **Iteración sobre DataTable:**
   ```csharp
   foreach (DataRow fila in dataTableXml.Rows)
   {
       XElement elemento = new XElement("Item");
       foreach (DataColumn columna in dataTableXml.Columns)
       {
           elemento.Add(new XElement(columna.ColumnName, fila[columna] ?? ""));
       }
       raiz.Add(elemento);
   }
   ```
5. Ejecuta `doc.Save(rutaArchivoActual)`
6. Establece `archivoModificado = false`
7. Llama a `ActualizarEstadoBotones()`
8. Muestra mensaje de éxito

**Formato XML generado:**
```xml
<?xml version="1.0" encoding="utf-8"?>
<Datos>
  <Item>
    <ID>1</ID>
    <Nombre>Ejemplo</Nombre>
    <Valor>100</Valor>
  </Item>
  <Item>
    <ID>2</ID>
    <Nombre>Otro</Nombre>
    <Valor>200</Valor>
  </Item>
</Datos>
```

---

### **7. ❌ BOTÓN ELIMINAR REGISTRO**

**Método asociado:**
```csharp
private void btnEliminarRegistro_Click(object sender, EventArgs e)
```

**Estado inicial:** Deshabilitado  
**Habilitado cuando:** Hay archivo abierto Y existen datos (`dataTableXml.Rows.Count > 0`)

**Función:** Elimina registros/filas individuales del DataGridView sin eliminar el archivo

**Flujo de ejecución:**
1. **Validación de selección:**
   ```csharp
   if (dataGridViewXml.SelectedRows.Count == 0 && dataGridViewXml.CurrentRow == null)
   {
       // Muestra mensaje informativo
       return;
   }
   ```

2. Solicita confirmación con `MessageBoxIcon.Question`

3. **Lógica de eliminación (soporta dos modos):**
   
   **Modo A: Selección múltiple**
   ```csharp
   if (dataGridViewXml.SelectedRows.Count > 0)
   {
       foreach (DataGridViewRow fila in dataGridViewXml.SelectedRows)
       {
           if (!fila.IsNewRow)  // Evita eliminar fila de inserción
           {
               dataGridViewXml.Rows.Remove(fila);
           }
       }
   }
   ```

   **Modo B: Fila actual (single)**
   ```csharp
   else if (dataGridViewXml.CurrentRow != null && !dataGridViewXml.CurrentRow.IsNewRow)
   {
       dataGridViewXml.Rows.Remove(dataGridViewXml.CurrentRow);
   }
   ```

4. Marca `archivoModificado = true`
5. Llama a `ActualizarEstadoBotones()`
6. Llama a `ActualizarTreeView()` para sincronizar vistas
7. Muestra mensaje de éxito

**Características destacadas:**
- ✅ Soporta eliminación múltiple (Ctrl+Click para seleccionar varias filas)
- ✅ Protege contra eliminación de fila de inserción (IsNewRow)
- ✅ Sincroniza automáticamente TreeView y DataGridView
- ✅ NO elimina el archivo, solo registros
- ✅ Requiere "Guardar" para persistir cambios

**Diferencia clave con "Eliminar Archivo":**
| Eliminar Registro | Eliminar Archivo |
|-------------------|------------------|
| Elimina filas de datos | Elimina archivo del disco |
| Cambios reversibles (antes de guardar) | Irreversible |
| Archivo sigue existiendo | Archivo desaparece completamente |
| Requiere guardar | Efecto inmediato |

---

## 🔧 MÉTODOS PRINCIPALES

### **CargarArchivoXml(string rutaArchivo)**

**Signatura:**
```csharp
private void CargarArchivoXml(string rutaArchivo)
```

**Propósito:** Carga, parsea y visualiza un archivo XML completo

**Parámetros:**
- `rutaArchivo` (string): Ruta absoluta del archivo XML a cargar

**Proceso detallado:**

#### **Paso 1: Carga del documento XML**
```csharp
XDocument doc = XDocument.Load(rutaArchivo);
```
- Usa LINQ to XML para parsear el archivo
- Lanza excepciones si XML está mal formado

#### **Paso 2: Construcción del TreeView**
```csharp
treeViewXml.Nodes.Clear();
TreeNode nodoRaiz = new TreeNode(doc.Root?.Name.LocalName ?? "Root");
CargarNodosXml(doc.Root, nodoRaiz);
treeViewXml.Nodes.Add(nodoRaiz);
nodoRaiz.Expand();
```
- Limpia nodos existentes
- Crea nodo raíz con nombre del elemento XML raíz
- Llama recursivamente a `CargarNodosXml()` para procesar hijos
- Expande nodo raíz para visibilidad inmediata

#### **Paso 3: Construcción del DataTable**
```csharp
dataTableXml = new DataTable();
var elementos = doc.Root?.Elements().ToList();

if (elementos != null && elementos.Count > 0)
{
    // Crear columnas basándose en primer elemento
    var primeraFila = elementos[0];
    foreach (var elemento in primeraFila.Elements())
    {
        dataTableXml.Columns.Add(elemento.Name.LocalName);
    }

    // Llenar filas
    foreach (var elemento in elementos)
    {
        DataRow fila = dataTableXml.NewRow();
        foreach (var hijo in elemento.Elements())
        {
            if (dataTableXml.Columns.Contains(hijo.Name.LocalName))
            {
                fila[hijo.Name.LocalName] = hijo.Value;
            }
        }
        dataTableXml.Rows.Add(fila);
    }
}
```

**Algoritmo de conversión XML → DataTable:**
1. Obtiene todos los elementos hijos del raíz
2. Analiza primer elemento para determinar columnas
3. Crea columnas en DataTable
4. Itera sobre cada elemento XML
5. Crea DataRow por cada elemento
6. Mapea elementos XML a columnas del DataTable
7. Agrega fila completada al DataTable

#### **Paso 4: Configuración del DataGridView**
```csharp
dataGridViewXml.DataSource = dataTableXml;
dataGridViewXml.ReadOnly = true;
dataGridViewXml.AllowUserToAddRows = false;
```
- Enlaza DataTable al DataGridView (binding automático)
- Establece modo solo lectura inicialmente
- Deshabilita fila de inserción automática

#### **Paso 5: Actualización de estado**
```csharp
rutaArchivoActual = rutaArchivo;
lblRutaArchivo.Text = $"Archivo: {rutaArchivoActual}";
archivoModificado = false;
ActualizarEstadoBotones();
```

**Manejo de errores:**
```csharp
catch (Exception ex)
{
    MessageBox.Show($"Error al cargar el archivo XML: {ex.Message}", 
        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
}
```

**Excepciones comunes capturadas:**
- `XmlException`: XML mal formado
- `FileNotFoundException`: Archivo no existe
- `UnauthorizedAccessException`: Sin permisos de lectura
- `IOException`: Archivo en uso

---

### **CargarNodosXml(XElement? elemento, TreeNode nodo)**

**Signatura:**
```csharp
private void CargarNodosXml(XElement? elemento, TreeNode nodo)
```

**Propósito:** Método recursivo para construir árbol jerárquico del XML

**Parámetros:**
- `elemento` (XElement?): Elemento XML actual a procesar
- `nodo` (TreeNode): Nodo del TreeView donde agregar hijos

**Algoritmo recursivo:**

```csharp
if (elemento == null) return;  // Caso base

foreach (var hijo in elemento.Elements())
{
    TreeNode nodoHijo = new TreeNode(hijo.Name.LocalName);

    // Si es nodo hoja con valor, mostrar formato "Nombre: Valor"
    if (!hijo.HasElements && !string.IsNullOrWhiteSpace(hijo.Value))
    {
        nodoHijo.Text = $"{hijo.Name.LocalName}: {hijo.Value}";
    }

    // Llamada recursiva para procesar elementos anidados
    CargarNodosXml(hijo, nodoHijo);
    
    nodo.Nodes.Add(nodoHijo);
}
```

**Lógica de visualización:**
1. **Elementos con hijos:** Solo muestra nombre del elemento
2. **Elementos hoja con valor:** Muestra formato "Nombre: Valor"
3. **Elementos vacíos:** Solo muestra nombre

**Ejemplo de jerarquía procesada:**
```
Datos
├── Item
│   ├── ID: 1
│   ├── Nombre: Producto A
│   └── Valor: 100
└── Item
    ├── ID: 2
    ├── Nombre: Producto B
    └── Valor: 200
```

**Complejidad:** O(n) donde n = número total de elementos XML

---

### **CrearNuevoArchivoXml(string nombreRaiz, string columnasTexto)**

**Signatura:**
```csharp
private void CrearNuevoArchivoXml(string nombreRaiz, string columnasTexto)
```

**Propósito:** Inicializa estructura de nuevo archivo XML vacío

**Parámetros:**
- `nombreRaiz` (string): Nombre del elemento raíz del XML
- `columnasTexto` (string): Columnas separadas por coma (ej: "ID,Nombre,Valor")

**Proceso:**

#### **Paso 1: Parseo de columnas**
```csharp
string[] columnas = columnasTexto.Split(',')
    .Select(c => c.Trim())           // Elimina espacios
    .Where(c => !string.IsNullOrEmpty(c))  // Filtra vacíos
    .ToArray();
```

#### **Paso 2: Validación**
```csharp
if (columnas.Length == 0)
{
    MessageBox.Show("Debes especificar al menos una columna.", 
        "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    return;
}
```

#### **Paso 3: Creación de DataTable**
```csharp
dataTableXml = new DataTable();
foreach (string columna in columnas)
{
    dataTableXml.Columns.Add(columna);
}
```

#### **Paso 4: Fila inicial vacía**
```csharp
DataRow fila = dataTableXml.NewRow();
dataTableXml.Rows.Add(fila);
```
- Proporciona fila inicial para que usuario empiece a escribir
- Valores iniciales son `null`

#### **Paso 5: Configuración de DataGridView**
```csharp
dataGridViewXml.DataSource = dataTableXml;
dataGridViewXml.ReadOnly = false;         // Modo edición activo
dataGridViewXml.AllowUserToAddRows = true;  // Permite agregar filas
```

#### **Paso 6: Construcción de TreeView básico**
```csharp
treeViewXml.Nodes.Clear();
TreeNode nodoRaiz = new TreeNode(nombreRaiz);
treeViewXml.Nodes.Add(nodoRaiz);
nodoRaiz.Expand();
```
- TreeView muestra solo nodo raíz inicialmente
- Se actualizará cuando usuario agregue datos

#### **Paso 7: Estado inicial**
```csharp
rutaArchivoActual = null;  // Indica que es archivo nuevo
lblRutaArchivo.Text = "Nuevo archivo (sin guardar)";
archivoModificado = true;  // Marca como modificado desde inicio
ActualizarEstadoBotones();
```

**Ejemplo de uso:**
```csharp
CrearNuevoArchivoXml("Productos", "ID, Nombre, Precio, Stock");
```

**Resultado:**
- DataTable con 4 columnas: ID, Nombre, Precio, Stock
- 1 fila vacía lista para edición
- TreeView con nodo "Productos"
- Archivo marcado como no guardado

---

### **ActualizarEstadoBotones()**

**Signatura:**
```csharp
private void ActualizarEstadoBotones()
```

**Propósito:** Gestiona habilitación/deshabilitación inteligente de botones según estado de la aplicación

**Lógica de estado:**

```csharp
// Variables de estado calculadas
bool archivoAbierto = !string.IsNullOrEmpty(rutaArchivoActual) || dataTableXml != null;
bool hayDatos = dataTableXml != null && dataTableXml.Rows.Count > 0;
```

**Reglas de habilitación:**

| Botón | Condición para habilitarse | Lógica |
|-------|---------------------------|--------|
| **btnAbrir** | Siempre habilitado | Usuario siempre puede abrir archivos |
| **btnNuevo** | Siempre habilitado | Usuario siempre puede crear nuevos |
| **btnEditar** | `archivoAbierto` | Requiere archivo cargado o creado |
| **btnEliminarArchivo** | `rutaArchivoActual != null` | Solo archivos guardados en disco |
| **btnEliminarRegistro** | `archivoAbierto && hayDatos` | Requiere archivo Y datos existentes |
| **btnRenombrar** | `rutaArchivoActual != null` | Solo archivos guardados en disco |
| **btnGuardar** | `archivoModificado \|\| archivoAbierto` | Cambios pendientes O archivo activo |

**Implementación:**
```csharp
btnEditar.Enabled = archivoAbierto;
btnEliminarArchivo.Enabled = !string.IsNullOrEmpty(rutaArchivoActual);
btnEliminarRegistro.Enabled = archivoAbierto && hayDatos;
btnRenombrar.Enabled = !string.IsNullOrEmpty(rutaArchivoActual);
btnGuardar.Enabled = archivoModificado || (!string.IsNullOrEmpty(rutaArchivoActual) && archivoAbierto);
```

**Llamado desde:**
- Constructor del formulario (inicialización)
- `CargarArchivoXml()` (después de cargar)
- `CrearNuevoArchivoXml()` (después de crear)
- `btnEliminarRegistro_Click()` (después de eliminar registros)
- `GuardarArchivo()` (después de guardar)
- `LimpiarInterfaz()` (al resetear)
- `DataGridViewXml_CellValueChanged()` (al modificar datos)

**Beneficios:**
- ✅ Previene errores de usuario (botones deshabilitados cuando no aplican)
- ✅ Interfaz intuitiva (feedback visual del estado)
- ✅ Consistencia de estado en toda la aplicación

---

### **ActualizarTreeView()**

**Signatura:**
```csharp
private void ActualizarTreeView()
```

**Propósito:** Reconstruye TreeView basándose en el contenido actual del DataTable

**Uso principal:** Sincronizar TreeView después de modificaciones en DataGridView (especialmente al eliminar registros)

**Proceso:**

#### **Paso 1: Validación**
```csharp
if (dataTableXml == null) return;
```

#### **Paso 2: Limpieza**
```csharp
treeViewXml.Nodes.Clear();
```

#### **Paso 3: Construcción del árbol**
```csharp
TreeNode nodoRaiz = new TreeNode("Datos");

foreach (DataRow fila in dataTableXml.Rows)
{
    TreeNode nodoItem = new TreeNode("Item");
    
    foreach (DataColumn columna in dataTableXml.Columns)
    {
        string valor = fila[columna]?.ToString() ?? "";
        TreeNode nodoPropiedad = new TreeNode($"{columna.ColumnName}: {valor}");
        nodoItem.Nodes.Add(nodoPropiedad);
    }
    
    nodoRaiz.Nodes.Add(nodoItem);
}
```

**Algoritmo:**
1. Crea nodo raíz "Datos"
2. Por cada fila del DataTable:
   - Crea nodo "Item"
   - Por cada columna de la fila:
     - Obtiene valor (null-safe)
     - Crea nodo hijo con formato "NombreColumna: Valor"
     - Agrega nodo hijo al nodo Item
   - Agrega nodo Item al nodo raíz
3. Agrega nodo raíz al TreeView
4. Expande nodo raíz

#### **Paso 4: Visualización**
```csharp
treeViewXml.Nodes.Add(nodoRaiz);
nodoRaiz.Expand();
```

**Ejemplo de resultado:**
```
Datos (expandido)
├── Item
│   ├── ID: 1
│   ├── Nombre: Producto A
│   └── Precio: 100
├── Item
│   ├── ID: 2
│   ├── Nombre: Producto B
│   └── Precio: 200
└── Item
    ├── ID: 3
    ├── Nombre: Producto C
    └── Precio: 300
```

**Diferencia con `CargarNodosXml()`:**
- `CargarNodosXml()`: Convierte XDocument → TreeView (carga inicial)
- `ActualizarTreeView()`: Convierte DataTable → TreeView (sincronización)

**Complejidad:** O(n × m) donde n = filas y m = columnas

---

### **ConfirmarCambiosSinGuardar()**

**Signatura:**
```csharp
private bool ConfirmarCambiosSinGuardar()
```

**Propósito:** Solicita confirmación al usuario antes de descartar cambios no guardados

**Retorno:**
- `true`: Usuario confirma continuar sin guardar
- `false`: Usuario cancela la operación

**Implementación:**
```csharp
DialogResult resultado = MessageBox.Show(
    "Tienes cambios sin guardar. ¿Deseas continuar sin guardar?",
    "Cambios sin guardar",
    MessageBoxButtons.YesNo,
    MessageBoxIcon.Question);

return resultado == DialogResult.Yes;
```

**Llamado desde:**
1. `btnAbrir_Click()` - Antes de abrir otro archivo
2. `btnNuevo_Click()` - Antes de crear nuevo archivo

**Flujo típico:**
```csharp
if (archivoModificado && !ConfirmarCambiosSinGuardar())
    return;  // Usuario cancela, termina operación

// Usuario confirmó, continúa con la operación
```

**Mejora sugerida (no implementada):**
Agregar opción de tres botones:
- **Guardar y continuar**
- **Continuar sin guardar**
- **Cancelar**

---

### **LimpiarInterfaz()**

**Signatura:**
```csharp
private void LimpiarInterfaz()
```

**Propósito:** Resetea la aplicación a su estado inicial limpio

**Acciones realizadas:**

#### **Paso 1: Reseteo de variables de estado**
```csharp
rutaArchivoActual = null;
dataTableXml = null;
archivoModificado = false;
```

#### **Paso 2: Limpieza de controles visuales**
```csharp
dataGridViewXml.DataSource = null;  // Desenlaza DataTable
treeViewXml.Nodes.Clear();          // Elimina todos los nodos
lblRutaArchivo.Text = "Ningún archivo seleccionado";
```

#### **Paso 3: Actualización de estado**
```csharp
ActualizarEstadoBotones();
```
- Deshabilita botones que requieren archivo abierto
- Deja habilitados solo "Abrir" y "Nuevo"

**Llamado desde:**
- `btnEliminarArchivo_Click()` - Después de eliminar archivo del disco

**Estado resultante:**
| Componente | Estado |
|------------|--------|
| `rutaArchivoActual` | `null` |
| `dataTableXml` | `null` |
| `archivoModificado` | `false` |
| DataGridView | Vacío, sin columnas |
| TreeView | Sin nodos |
| Label | "Ningún archivo seleccionado" |
| btnAbrir | Habilitado |
| btnNuevo | Habilitado |
| Resto de botones | Deshabilitados |

---

## 🔄 EVENTOS AUTOMÁTICOS

### **DataGridViewXml_CellValueChanged**

**Signatura:**
```csharp
private void DataGridViewXml_CellValueChanged(object? sender, DataGridViewCellEventArgs e)
```

**Propósito:** Detecta automáticamente cuando el usuario modifica valores en el DataGridView

**Trigger:** Se dispara cuando:
- Usuario edita y sale de una celda (pierde foco)
- Valor de la celda es diferente al valor original

**Acción:**
```csharp
archivoModificado = true;
ActualizarEstadoBotones();
```

**Efecto cascada:**
1. Marca archivo como modificado
2. Habilita botón "Guardar"
3. Activa advertencia al intentar cerrar sin guardar

**Registro del evento:**
```csharp
// En el constructor
dataGridViewXml.CellValueChanged += DataGridViewXml_CellValueChanged;
```

**Limitaciones:**
- No detecta eliminación de filas completas (manejado manualmente en `btnEliminarRegistro_Click`)
- No detecta cambios mientras la celda está en edición activa (solo al salir)

---

## 📊 FLUJO DE DATOS COMPLETO

```
┌─────────────────────────────────────────────────────────────────┐
│                         INICIO                                   │
│                   (Usuario abre aplicación)                      │
└────────────────────────────┬────────────────────────────────────┘
                             │
                    ┌────────┴────────┐
                    │                 │
              ┌─────▼─────┐     ┌────▼────┐
              │   ABRIR   │     │  NUEVO  │
              │  ARCHIVO  │     │ ARCHIVO │
              └─────┬─────┘     └────┬────┘
                    │                │
                    │                │
              ┌─────▼────────────────▼─────┐
              │    XDocument / DataTable    │
              │   (Representación interna)  │
              └─────┬───────────────┬───────┘
                    │               │
          ┌─────────▼────┐    ┌────▼─────────┐
          │  TreeView    │    │ DataGridView │
          │  (Visual     │    │  (Editable)  │
          │  jerárquico) │    │              │
          └─────────┬────┘    └────┬─────────┘
                    │               │
                    │         ┌─────▼──────┐
                    │         │   EDITAR   │
                    │         │   (Modo)   │
                    │         └─────┬──────┘
                    │               │
                    │         ┌─────▼──────────────┐
                    │         │ Usuario modifica   │
                    │         │ datos en celdas    │
                    │         └─────┬──────────────┘
                    │               │
                    │         ┌─────▼──────────────┐
                    │         │ CellValueChanged   │
                    │         │ archivoModificado  │
                    │         │ = true             │
                    │         └─────┬──────────────┘
                    │               │
                    └───────────────┤
                                    │
                    ┌───────────────▼───────────────┐
                    │    Operaciones opcionales:    │
                    │  - Eliminar registros         │
                    │  - Agregar nuevas filas       │
                    │  - ActualizarTreeView()       │
                    └───────────────┬───────────────┘
                                    │
                            ┌───────▼───────┐
                            │    GUARDAR    │
                            └───────┬───────┘
                                    │
                    ┌───────────────▼───────────────┐
                    │  DataTable → XDocument         │
                    │  Serialización XML             │
                    └───────────────┬───────────────┘
                                    │
                            ┌───────▼───────┐
                            │ doc.Save()    │
                            │ Escribir disco│
                            └───────┬───────┘
                                    │
                                    ▼
                          ┌─────────────────┐
                          │ archivoModificado│
                          │ = false          │
                          └─────────────────┘
```

---

## 📝 VARIABLES DE ESTADO

### **Tabla de Variables Privadas**

| Variable | Tipo | Propósito | Valores posibles |
|----------|------|-----------|------------------|
| `rutaArchivoActual` | `string?` | Almacena ruta completa del archivo actual | `null` (archivo nuevo/no guardado) o ruta absoluta |
| `dataTableXml` | `DataTable?` | Estructura de datos en memoria | `null` (sin datos) o DataTable con columnas y filas |
| `archivoModificado` | `bool` | Flag de cambios pendientes | `true` (hay cambios sin guardar) o `false` (todo guardado) |

### **Estados de la Aplicación**

#### **Estado 1: Inicial (sin archivo)**
```csharp
rutaArchivoActual = null;
dataTableXml = null;
archivoModificado = false;
```
**Botones habilitados:** Abrir, Nuevo

---

#### **Estado 2: Archivo abierto (sin modificar)**
```csharp
rutaArchivoActual = "C:\\Users\\...\\archivo.xml";
dataTableXml = <instancia con datos>;
archivoModificado = false;
```
**Botones habilitados:** Abrir, Nuevo, Editar, Eliminar Archivo, Eliminar Registro, Renombrar, Guardar

---

#### **Estado 3: Archivo abierto (modificado)**
```csharp
rutaArchivoActual = "C:\\Users\\...\\archivo.xml";
dataTableXml = <instancia con datos>;
archivoModificado = true;  // ← Cambio clave
```
**Efectos:**
- Botón Guardar resaltado/importante
- Advertencia al intentar abrir otro archivo
- Advertencia al intentar crear nuevo archivo

---

#### **Estado 4: Archivo nuevo (sin guardar)**
```csharp
rutaArchivoActual = null;  // ← Indica que no está guardado
dataTableXml = <instancia con estructura vacía>;
archivoModificado = true;
```
**Efectos:**
- Al hacer clic en Guardar → Muestra SaveFileDialog
- Botones de Eliminar Archivo y Renombrar deshabilitados (no hay archivo físico)

---

## 🛡️ VALIDACIONES Y SEGURIDAD

### **1. Validación de Cambios sin Guardar**

**Ubicación:** `btnAbrir_Click()`, `btnNuevo_Click()`

**Código:**
```csharp
if (archivoModificado && !ConfirmarCambiosSinGuardar())
    return;
```

**Flujo:**
1. ¿Hay cambios sin guardar? (`archivoModificado == true`)
2. Muestra confirmación: "¿Deseas continuar sin guardar?"
3. Si usuario dice "No" → Cancela operación
4. Si usuario dice "Sí" → Continúa (cambios se pierden)

---

### **2. Confirmaciones de Eliminación**

#### **Eliminar Archivo**
```csharp
DialogResult resultado = MessageBox.Show(
    $"¿Estás seguro de que deseas eliminar el archivo?\n\n{rutaArchivoActual}",
    "Confirmar eliminación",
    MessageBoxButtons.YesNo,
    MessageBoxIcon.Warning  // ⚠️ Icono de advertencia
);
```

#### **Eliminar Registros**
```csharp
DialogResult resultado = MessageBox.Show(
    "¿Estás seguro de que deseas eliminar el(los) registro(s) seleccionado(s)?",
    "Confirmar eliminación de registro",
    MessageBoxButtons.YesNo,
    MessageBoxIcon.Question  // ❓ Icono de pregunta
);
```

---

### **3. Validación de Existencia de Archivo**

**Antes de:**
- Renombrar
- Eliminar archivo

**Código:**
```csharp
if (string.IsNullOrEmpty(rutaArchivoActual))
    return;
```

**Previene:** Intentar operaciones de archivo sobre archivos no guardados

---

### **4. Validación de Selección de Registros**

**Antes de eliminar registros:**
```csharp
if (dataGridViewXml.SelectedRows.Count == 0 && dataGridViewXml.CurrentRow == null)
{
    MessageBox.Show("Por favor, selecciona un registro para eliminar.",
        "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
    return;
}
```

---

### **5. Protección contra Fila de Inserción**

**Al eliminar registros:**
```csharp
if (!fila.IsNewRow)  // Solo eliminar filas reales, no la fila de inserción
{
    dataGridViewXml.Rows.Remove(fila);
}
```

**Previene:** Eliminar accidentalmente la fila en blanco usada para agregar nuevos registros

---

### **6. Manejo Completo de Excepciones**

**Todas las operaciones críticas están envueltas en try-catch:**

```csharp
try
{
    // Operación potencialmente peligrosa
    File.Delete(rutaArchivoActual);
}
catch (Exception ex)
{
    MessageBox.Show($"Error al eliminar el archivo: {ex.Message}", 
        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
}
```

**Operaciones protegidas:**
- Carga de archivos XML
- Guardado de archivos
- Eliminación de archivos
- Renombrado de archivos
- Creación de nuevos archivos
- Eliminación de registros

---

### **7. Validación de Entrada de Usuario**

#### **Crear Nuevo Archivo - Validación de Columnas**
```csharp
string[] columnas = columnasTexto.Split(',')
    .Select(c => c.Trim())
    .Where(c => !string.IsNullOrEmpty(c))
    .ToArray();

if (columnas.Length == 0)
{
    MessageBox.Show("Debes especificar al menos una columna.", 
        "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    return;
}
```

#### **Renombrar - Validación de Nombre**
```csharp
string nuevoNombre = txtNuevoNombre.Text.Trim();
if (!string.IsNullOrEmpty(nuevoNombre))
{
    // Proceder con renombrado
}
```

---

### **8. Validación de DataSource**

**Antes de editar:**
```csharp
if (dataGridViewXml.DataSource != null)
{
    // Habilitar edición
}
```

**Antes de guardar:**
```csharp
if (dataTableXml == null || string.IsNullOrEmpty(rutaArchivoActual))
    return;
```

---

### **Tabla Resumen de Validaciones**

| Operación | Validación | Tipo de Mensaje |
|-----------|------------|-----------------|
| Abrir archivo | Cambios sin guardar | Question |
| Nuevo archivo | Cambios sin guardar | Question |
| Eliminar archivo | Confirmación | Warning |
| Eliminar registro | Confirmación + Selección | Question |
| Renombrar | Existencia de archivo | N/A (silencioso) |
| Guardar | DataTable no null | N/A (silencioso) |
| Editar | DataSource existe | N/A (silencioso) |
| Crear nuevo | Al menos 1 columna | Warning |

---

## 🎬 CICLOS DE VIDA TÍPICOS

### **Escenario 1: Abrir y Editar Archivo Existente**

```
┌──────────────────────────────────────┐
│ 1. Usuario hace clic en "Abrir"     │
├──────────────────────────────────────┤
│ → btnAbrir_Click()                   │
│   ├─ Verifica archivoModificado      │
│   └─ Muestra OpenFileDialog          │
└──────────────┬───────────────────────┘
               │
┌──────────────▼───────────────────────┐
│ 2. Usuario selecciona archivo.xml   │
├──────────────────────────────────────┤
│ → CargarArchivoXml(ruta)             │
│   ├─ XDocument.Load()                │
│   ├─ Construye TreeView              │
│   ├─ Crea DataTable                  │
│   ├─ Enlaza DataGridView             │
│   └─ ActualizarEstadoBotones()       │
└──────────────┬───────────────────────┘
               │
┌──────────────▼───────────────────────┐
│ 3. Usuario hace clic en "Editar"    │
├──────────────────────────────────────┤
│ → btnEditar_Click()                  │
│   ├─ ReadOnly = false                │
│   ├─ AllowUserToAddRows = true       │
│   └─ Muestra mensaje informativo     │
└──────────────┬───────────────────────┘
               │
┌──────────────▼───────────────────────┐
│ 4. Usuario modifica celdas           │
├──────────────────────────────────────┤
│ → DataGridViewXml_CellValueChanged   │
│   ├─ archivoModificado = true        │
│   └─ ActualizarEstadoBotones()       │
└──────────────┬───────────────────────┘
               │
┌──────────────▼───────────────────────┐
│ 5. Usuario hace clic en "Guardar"   │
├──────────────────────────────────────┤
│ → btnGuardar_Click()                 │
│   └─ GuardarArchivo()                │
│      ├─ DataTable → XDocument        │
│      ├─ doc.Save(ruta)               │
│      ├─ archivoModificado = false    │
│      └─ Mensaje de éxito             │
└──────────────────────────────────────┘
```

---

### **Escenario 2: Crear Archivo Nuevo**

```
┌──────────────────────────────────────┐
│ 1. Usuario hace clic en "Nuevo"     │
├──────────────────────────────────────┤
│ → btnNuevo_Click()                   │
│   ├─ Verifica archivoModificado      │
│   └─ Muestra formulario modal        │
└──────────────┬───────────────────────┘
               │
┌──────────────▼───────────────────────┐
│ 2. Usuario ingresa configuración    │
├──────────────────────────────────────┤
│ • Elemento raíz: "Productos"         │
│ • Columnas: "ID, Nombre, Precio"     │
│ → Clic en "Crear"                    │
└──────────────┬───────────────────────┘
               │
┌──────────────▼───────────────────────┐
│ 3. CrearNuevoArchivoXml()            │
├──────────────────────────────────────┤
│   ├─ Parsea columnas                 │
│   ├─ Crea DataTable                  │
│   ├─ Agrega fila vacía               │
│   ├─ Configura DataGridView editable │
│   ├─ Crea TreeView básico            │
│   ├─ rutaArchivoActual = null        │
│   └─ archivoModificado = true        │
└──────────────┬───────────────────────┘
               │
┌──────────────▼───────────────────────┐
│ 4. Usuario llena datos en tabla     │
├──────────────────────────────────────┤
│ • Fila 1: 1, Laptop, 1500            │
│ • Fila 2: 2, Mouse, 25               │
│ → CellValueChanged (cada edición)    │
└──────────────┬───────────────────────┘
               │
┌──────────────▼───────────────────────┐
│ 5. Usuario hace clic en "Guardar"   │
├──────────────────────────────────────┤
│ → btnGuardar_Click()                 │
│   ├─ Detecta rutaArchivoActual==null │
│   └─ Llama GuardarComo()             │
└──────────────┬───────────────────────┘
               │
┌──────────────▼───────────────────────┐
│ 6. GuardarComo()                     │
├──────────────────────────────────────┤
│ → Muestra SaveFileDialog             │
│   ├─ Usuario elige ubicación         │
│   ├─ Asigna rutaArchivoActual        │
│   └─ Llama GuardarArchivo()          │
│      ├─ Crea XML desde DataTable     │
│      ├─ Guarda en disco              │
│      └─ archivoModificado = false    │
└──────────────────────────────────────┘
```

---

### **Escenario 3: Eliminar Registros Específicos**

```
┌──────────────────────────────────────┐
│ 1. Archivo abierto con 5 registros  │
├──────────────────────────────────────┤
│ DataGridView muestra:                │
│  ☐ Fila 1                            │
│  ☑ Fila 2  ← Seleccionada            │
│  ☑ Fila 3  ← Seleccionada            │
│  ☐ Fila 4                            │
│  ☐ Fila 5                            │
└──────────────┬───────────────────────┘
               │
┌──────────────▼───────────────────────┐
│ 2. Clic en "Eliminar Registro"      │
├──────────────────────────────────────┤
│ → btnEliminarRegistro_Click()        │
│   ├─ Valida SelectedRows.Count > 0   │
│   └─ Muestra confirmación            │
└──────────────┬───────────────────────┘
               │
┌──────────────▼───────────────────────┐
│ 3. Usuario confirma eliminación     │
├──────────────────────────────────────┤
│ → Iteración sobre filas seleccionadas│
│   ├─ Valida !fila.IsNewRow           │
│   └─ dataGridViewXml.Rows.Remove()   │
└──────────────┬───────────────────────┘
               │
┌──────────────▼───────────────────────┐
│ 4. Actualización post-eliminación   │
├──────────────────────────────────────┤
│   ├─ archivoModificado = true        │
│   ├─ ActualizarEstadoBotones()       │
│   ├─ ActualizarTreeView()            │
│   └─ Mensaje de éxito                │
└──────────────┬───────────────────────┘
               │
┌──────────────▼───────────────────────┐
│ 5. Estado resultante                │
├──────────────────────────────────────┤
│ DataGridView ahora tiene 3 registros:│
│  ☐ Fila 1 (original)                 │
│  ☐ Fila 4 (era la 4ta)               │
│  ☐ Fila 5 (era la 5ta)               │
│                                       │
│ TreeView sincronizado                │
│ Botón "Guardar" habilitado           │
└──────────────┬───────────────────────┘
               │
┌──────────────▼───────────────────────┐
│ 6. Usuario guarda cambios            │
├──────────────────────────────────────┤
│ → btnGuardar_Click()                 │
│   ├─ XML generado con 3 <Item>       │
│   ├─ Sobrescribe archivo original    │
│   └─ archivoModificado = false       │
└──────────────────────────────────────┘
```

---

### **Escenario 4: Renombrar Archivo**

```
┌──────────────────────────────────────┐
│ 1. Archivo actual: "datos.xml"      │
├──────────────────────────────────────┤
│ Ruta: C:\Users\Documents\datos.xml   │
└──────────────┬───────────────────────┘
               │
┌──────────────▼───────────────────────┐
│ 2. Clic en "Renombrar"               │
├──────────────────────────────────────┤
│ → btnRenombrar_Click()               │
│   ├─ Extrae "datos" (sin extensión)  │
│   ├─ Extrae "C:\Users\Documents"     │
│   └─ Muestra formulario modal        │
└──────────────┬───────────────────────┘
               │
┌──────────────▼───────────────────────┐
│ 3. Usuario ingresa nuevo nombre     │
├──────────────────────────────────────┤
│ TextBox: "productos_2024"            │
│ → Clic en "Renombrar"                │
└──────────────┬───────────────────────┘
               │
┌──────────────▼───────────────────────┐
│ 4. Ejecución del renombrado          │
├──────────────────────────────────────┤
│   ├─ Valida nombre no vacío          │
│   ├─ Construye nueva ruta:           │
│   │  "C:\Users\...\productos_2024.xml"│
│   ├─ File.Move(vieja, nueva)         │
│   ├─ rutaArchivoActual = nuevaRuta   │
│   └─ Actualiza lblRutaArchivo        │
└──────────────┬───────────────────────┘
               │
┌──────────────▼───────────────────────┐
│ 5. Estado resultante                │
├──────────────────────────────────────┤
│ Archivo en disco: "productos_2024.xml"│
│ Label muestra nueva ruta             │
│ Contenido XML sin cambios            │
│ DataGridView/TreeView sin cambios    │
└──────────────────────────────────────┘
```

---

## 🔍 FORMATO XML SOPORTADO

### **Estructura Esperada/Generada**

```xml
<?xml version="1.0" encoding="utf-8"?>
<Datos>
  <Item>
    <ID>1</ID>
    <Nombre>Producto A</Nombre>
    <Precio>100.50</Precio>
    <Stock>25</Stock>
  </Item>
  <Item>
    <ID>2</ID>
    <Nombre>Producto B</Nombre>
    <Precio>250.00</Precio>
    <Stock>10</Stock>
  </Item>
  <Item>
    <ID>3</ID>
    <Nombre>Producto C</Nombre>
    <Precio>75.25</Precio>
    <Stock>50</Stock>
  </Item>
</Datos>
```

---

### **Especificaciones Técnicas**

| Elemento | Descripción | Notas |
|----------|-------------|-------|
| **Declaración XML** | `<?xml version="1.0" encoding="utf-8"?>` | UTF-8 siempre |
| **Elemento raíz** | `<Datos>` | Personalizable al crear nuevo |
| **Elementos hijos** | `<Item>` | Fijo, representa cada registro |
| **Propiedades** | `<NombreColumna>Valor</NombreColumna>` | Elementos, NO atributos |
| **Jerarquía máxima** | 3 niveles | Raíz → Item → Propiedades |

---

### **Mapeo DataTable ↔ XML**

#### **DataTable → XML**
```csharp
DataTable:
┌──────┬──────────┬─────────┐
│  ID  │  Nombre  │  Precio │
├──────┼──────────┼─────────┤
│  1   │ Laptop   │  1500   │
│  2   │ Mouse    │   25    │
└──────┴──────────┴─────────┘

XML:
<Datos>
  <Item>
    <ID>1</ID>
    <Nombre>Laptop</Nombre>
    <Precio>1500</Precio>
  </Item>
  <Item>
    <ID>2</ID>
    <Nombre>Mouse</Nombre>
    <Precio>25</Precio>
  </Item>
</Datos>
```

#### **XML → DataTable**
Algoritmo:
1. Tomar primer `<Item>` como plantilla
2. Crear columnas por cada elemento hijo de `<Item>`
3. Por cada `<Item>` subsecuente, crear fila
4. Mapear cada propiedad a su columna correspondiente

---

### **Limitaciones del Formato**

❌ **No soportado actualmente:**
- Atributos XML (`<Item id="1" nombre="Laptop" />`)
- Jerarquías complejas (nodos anidados más allá de 3 niveles)
- Múltiples raíces
- Comentarios XML
- CDATA sections
- Namespaces XML

✅ **Soportado:**
- Elementos simples texto
- Valores vacíos (`<Precio></Precio>` → celda vacía)
- Cualquier número de columnas
- Cualquier número de registros
- Nombres de elementos Unicode

---

## ⚙️ TECNOLOGÍAS Y DEPENDENCIAS

### **Framework y Lenguaje**

```csharp
Target: .NET 8.0
Lenguaje: C# 12.0
UI Framework: Windows Forms
```

---

### **Namespaces Utilizados**

| Namespace | Uso |
|-----------|-----|
| `System.Data` | DataTable, DataRow, DataColumn |
| `System.Xml` | XmlException (manejo de errores) |
| `System.Xml.Linq` | XDocument, XElement, XAttribute (LINQ to XML) |
| `System.Windows.Forms` | Form, Button, DataGridView, TreeView, etc. |
| `System.IO` | File, Path (operaciones de archivo) |
| `System.Linq` | LINQ queries (Select, Where, ToArray) |

---

### **Componentes Windows Forms**

| Componente | Nombre de Variable | Propósito |
|------------|-------------------|-----------|
| Form | Form1 | Ventana principal |
| Panel | panelTop | Contenedor de botones |
| SplitContainer | splitContainer1 | Divide vista en 2 paneles |
| TreeView | treeViewXml | Vista jerárquica |
| DataGridView | dataGridViewXml | Vista tabular editable |
| Button | btnAbrir, btnNuevo, etc. | 7 botones de operación |
| Label | lblRutaArchivo | Muestra ruta actual |

---

### **Patrones de Diseño Utilizados**

| Patrón | Implementación |
|--------|----------------|
| **Event-Driven** | Todos los botones y DataGridView usan eventos |
| **Model-View** | DataTable (modelo) ↔ DataGridView/TreeView (vistas) |
| **Singleton** | Form1 es instancia única |
| **Template Method** | Métodos de creación de iconos siguen misma estructura |
| **Guard Clauses** | Validaciones al inicio de métodos (early return) |

---

### **Características de C# 12 Utilizadas**

```csharp
// Nullable reference types
private string? rutaArchivoActual;
private DataTable? dataTableXml;

// Null-coalescing operator
doc.Root?.Name.LocalName ?? "Root"

// String interpolation
$"Archivo: {rutaArchivoActual}"

// LINQ method syntax
.Select(c => c.Trim())
.Where(c => !string.IsNullOrEmpty(c))

// Object initializers
new OpenFileDialog
{
    Filter = "Archivos XML (*.xml)|*.xml",
    Title = "Seleccionar archivo XML"
};
```

---

## 💡 MEJORAS POTENCIALES

### **Funcionalidad**

1. **Soporte para atributos XML**
   ```xml
   <Item id="1" nombre="Producto" precio="100.50" />
   ```

2. **Validación con esquemas XSD**
   - Validar estructura antes de cargar
   - Generar XSD desde DataTable

3. **Búsqueda y filtrado**
   - Búsqueda de texto en registros
   - Filtros por columna
   - Ordenamiento avanzado

4. **Exportación multi-formato**
   - CSV
   - JSON
   - Excel
   - HTML

5. **Historial de cambios (Undo/Redo)**
   ```csharp
   Stack<DataTable> historial;
   btnDeshacer.Click += () => dataTableXml = historial.Pop();
   ```

6. **Vista previa de código XML raw**
   - Tab adicional con TextBox mostrando XML
   - Resaltado de sintaxis
   - Edición directa de XML

7. **Drag & Drop**
   - Arrastrar archivos .xml a la ventana
   - Cargar automáticamente

8. **Archivos recientes**
   - Menú File → Recent Files
   - Guardar en configuración de usuario

---

### **Interfaz de Usuario**

1. **Menú principal (MenuStrip)**
   ```
   File → Abrir, Nuevo, Guardar, Guardar Como, Salir
   Edit → Editar, Eliminar Registro
   View → Cambiar vista, Expandir todo, Contraer todo
   Tools → Validar XML, Opciones
   Help → Acerca de, Documentación
   ```

2. **Toolbar (ToolStrip)**
   - Iconos más grandes
   - Tooltips descriptivos

3. **Status bar (StatusStrip)**
   - Número de registros: "5 registros cargados"
   - Estado de guardado: "Guardado" / "Sin guardar"
   - Posición actual: "Fila 3 de 10"

4. **Temas visuales**
   - Modo claro/oscuro
   - Colores personalizables

5. **Atajos de teclado**
   ```csharp
   Ctrl+O → Abrir
   Ctrl+N → Nuevo
   Ctrl+S → Guardar
   Ctrl+E → Editar
   Delete → Eliminar registro seleccionado
   F2 → Renombrar
   ```

---

### **Rendimiento**

1. **Carga diferida (Lazy Loading)**
   - No cargar todo el archivo en memoria
   - Paginar registros grandes

2. **Caching de TreeView**
   - No reconstruir si DataTable no cambió

3. **Async/Await para I/O**
   ```csharp
   await Task.Run(() => XDocument.Load(rutaArchivo));
   ```

4. **Virtualización de DataGridView**
   - Para archivos con miles de registros

---

### **Robustez**

1. **Auto-guardado**
   - Guardar automáticamente cada N minutos
   - Archivo temporal de respaldo

2. **Logging**
   - Registrar errores en archivo log
   - Telemetría de uso

3. **Validación de datos**
   - Tipos de datos por columna (int, decimal, fecha)
   - Valores requeridos
   - Rangos válidos

4. **Manejo de archivos grandes**
   - Advertir si archivo > 100MB
   - Modo de solo lectura para archivos enormes

---

### **Código**

1. **Separación de responsabilidades**
   ```csharp
   class XmlFileManager { }  // Operaciones de archivo
   class DataConverter { }   // Conversión XML ↔ DataTable
   class IconGenerator { }   // Generación de iconos
   ```

2. **Internacionalización (i18n)**
   ```csharp
   Resources.Strings.btnAbrir  // "Open" / "Abrir" / "開く"
   ```

3. **Unit Testing**
   ```csharp
   [Test]
   public void GuardarArchivo_DataTableVacio_DebeCrearXmlVacio() { }
   ```

4. **Comentarios XML documentation**
   ```csharp
   /// <summary>
   /// Carga un archivo XML desde disco y lo muestra en la interfaz.
   /// </summary>
   /// <param name="rutaArchivo">Ruta absoluta del archivo XML a cargar.</param>
   /// <exception cref="XmlException">Si el XML está mal formado.</exception>
   public void CargarArchivoXml(string rutaArchivo) { }
   ```

---

## 📚 CONCLUSIÓN

Este procesador de archivos XML es una aplicación completa y funcional que ejemplifica:

✅ **Operaciones CRUD completas** sobre archivos XML  
✅ **Interfaz de usuario intuitiva** con controles bien organizados  
✅ **Validaciones robustas** y manejo de errores  
✅ **Sincronización de vistas** (TreeView ↔ DataGridView)  
✅ **Patrón Event-Driven** bien implementado  
✅ **Uso moderno de C# 12** y .NET 8

El código está estructurado de manera clara y mantenible, con métodos bien definidos y responsabilidades separadas. Es una excelente base para aprender procesamiento de XML en C# y puede ser extendido con las mejoras sugeridas según las necesidades específicas del proyecto.

---

## 📞 SOPORTE Y DOCUMENTACIÓN

**Autor:** [Tu Nombre]  
**Versión:** 1.0.0  
**Fecha:** [Fecha actual]  
**Licencia:** [Tu licencia]  

**Repositorio:** [URL del repositorio]  
**Issues:** [URL de issues]  
**Wiki:** [URL de documentación adicional]

---

*Documento generado automáticamente a partir del código fuente.*
