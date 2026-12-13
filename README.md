# ReMarket — Gestión de Tienda de Segunda Mano

Aplicación de escritorio desarrollada en **C# y Avalonia UI** siguiendo el patrón **MVVM** para la gestión del catálogo de artículos de una tienda de segunda mano.

El sistema consiste en el acceso a datos mediante flujos automatizados en **n8n**, combinando **PostgreSQL** para los datos y **Dropbox** para el almacenamiento de múltiples imágenes por producto.

---

## Funcionalidades principales

* **Navegación moderna:** Menú lateral con acceso a las secciones *Inicio*, *Subir producto* y *Explorar*.
* **Alta de productos y entidades relacionadas:**
  * Formulario con validación de campos obligatorios y bloque condicional para opciones y coste de envío.
  * Creación rápida de nuevas **categorías** y **estados de producto** directamente desde el formulario.
  * Selección múltiple de imágenes desde el equipo con previsualización en miniaturas y opción de descartar antes de publicar.
* **Exploración, búsqueda y CRUD completo:**
  * Listado en tiempo real con búsqueda por título o descripción y filtrado por categoría.
  * Panel de detalle completo del producto seleccionado.
  * Edición de productos a través de una ventana de modificación y borrado con confirmación previa.
* **Gestión de imagenes en la nube (Dropbox):**
  * Organización automática de imágenes por carpeta de registro (`/productos/{id}`).
  * Apartado de miniaturas en el detalle del producto e imagen predeterminada cuando un artículo no tiene imagenes.
  * Opción para ampliar cualquier imagen al pulsar sobre ella.
  * Posibilidad de añadir nuevas fotos o eliminar imágenes individuales desde el apartadp de edición, y eliminación automática de la carpeta en Dropbox al eliminar un producto.

---

## Tecnologías
| Capa | Tecnología | Uso en el proyecto |
| :--- | :--- | :--- |
| **Frontend / UI** | C# (.NET 10) · Avalonia UI · SukiUI · Material Icons | Interfaz de escritorio multiplataforma con diseño moderno y tema oscuro. |
| **Patrón de diseño** | MVVM (`CommunityToolkit.Mvvm`) | Separación entre Vistas (`.axaml`), ViewModels y Modelos sin lógica en el código oculto. |
| **Integración / API** | n8n (Webhooks REST) | Gestión de peticiones HTTP (`GET`, `POST`, `PUT`, `DELETE`) y transferencia binaria de archivos para las imagenes. |
| **Base de datos** | PostgreSQL | Persistencia relacional de `productos`, `categorias` y `estados_producto`. |
| **Almacenamiento** | Dropbox API (a través n8n) | Alojamiento en la nube de las imágenes asociadas a cada producto. |

---

## Imagenes

### Pantalla de inicio
![](CapturasDePantalla/inicio.png)

### Dar de alta un producto
![](CapturasDePantalla/crearProducto.png)

### Explorar productos
![](CapturasDePantalla/explorarProductos.png)

### Modificar un producto
![](CapturasDePantalla/modificarProducto.png)
