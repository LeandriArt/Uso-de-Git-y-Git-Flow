# Historias de usuario para Jira o Azure DevOps

Documento de preparación: la entrega válida requiere estas cinco historias en el tablero, no solamente en GitHub. Cada historia debe contener los criterios y los tres casos relacionados. Se incluyen pasos y resultados esperados en `PLAN_PRUEBAS.md`.

## HU01 — Iniciar sesión

Como administrador quiero iniciar sesión para acceder al inventario de productos.

**Aceptación**

- Con `admin` / `Inventario123!`, el sistema crea una sesión y muestra el inventario.
- La sesión permite acceder a las operaciones de productos.
- Los campos de usuario y contraseña permiten como máximo 50 y 100 caracteres, respectivamente.

**Rechazo**

- Con credenciales incorrectas, muestra «Usuario o contraseña incorrectos.» y no autoriza el inventario.
- Los caracteres que superan el máximo no se incorporan al campo; los valores límite no válidos tampoco crean una sesión.

**Pruebas:** TC01 (feliz), TC02 (negativa), TC03 (límites). Archivo: `PruebasFlujos.cs`.

## HU02 — Crear producto

Como administrador quiero registrar un producto para mantener actualizado el inventario.

**Aceptación**

- Permite guardar nombre, descripción, precio y cantidad, y muestra los datos persistidos al volver a cargar el listado.
- Acepta nombre de hasta 100 caracteres y descripción de hasta 500.
- Acepta precio desde 0.01 hasta 99999999 y cantidad desde 0 hasta 2147483647.

**Rechazo**

- Un nombre vacío presenta «El nombre es obligatorio.» y mantiene el formulario sin guardar.
- El modelo rechaza nombre o descripción que excedan sus máximos, precio fuera de su intervalo y cantidades negativas. La automatización de esta entrega verifica el rechazo por nombre vacío y los límites indicados en TC06; no automatiza todas las combinaciones posibles.

**Pruebas:** TC04 (feliz), TC05 (negativa), TC06 (límites: nombre 100, descripción 500, precio 0.01, cantidad 0).

## HU03 — Consultar productos

Como administrador quiero consultar los productos para conocer sus datos y existencias.

**Aceptación**

- Muestra nombre, descripción, precio, cantidad y acciones de cada producto guardado.
- Los valores se conservan al volver a cargar la página.
- Un nombre de 100 caracteres y una descripción de 500 se muestran completos sin desbordamiento horizontal en una ventana de escritorio de 1440 × 1000.

**Rechazo**

- Al solicitar `/Productos` sin sesión, redirige al login y no presenta la tabla de productos.
- No debe truncar los valores máximos almacenados ni desplazar las acciones fuera del ancho de la página en el tamaño verificado.

**Pruebas:** TC07 (feliz), TC08 (negativa), TC09 (límites).

## HU04 — Editar producto

Como administrador quiero modificar un producto para corregir sus datos y actualizar sus existencias.

**Aceptación**

- Desde Editar permite cambiar nombre, descripción, precio y cantidad del producto elegido.
- Tras guardar, el listado conserva los cambios después de una recarga.
- Acepta las mismas reglas y límites del modelo Producto que al crear.

**Rechazo**

- Si el nombre queda vacío, muestra el error y conserva los datos originales almacenados.
- No debe guardar parcialmente los otros cambios de un formulario inválido.

**Pruebas:** TC10 (feliz), TC11 (negativa), TC12 (límites: nombre 100, descripción 500, precio 0.01, cantidad 0).

## HU05 — Eliminar producto

Como administrador quiero eliminar un producto mediante confirmación para retirar registros que ya no necesito.

**Aceptación**

- Antes de borrar muestra los datos del producto seleccionado y solicita confirmación.
- Al confirmar elimina únicamente ese producto y conserva los demás.
- Si se elimina el último producto, muestra un listado vacío con «Todavía no hay productos registrados.».

**Rechazo**

- Si se rechaza la confirmación con Cancelar, no elimina ni modifica el producto.
- Abrir la página de confirmación no debe ejecutar la eliminación.

**Pruebas:** TC13 (feliz), TC14 (negativa: cancelar), TC15 (límite: pasar de uno a cero productos).
