# Practica de Sistema de Backend usando Arquitectura por 

El proyecto trata de una agenda que esta conformada por la siguiente estructura de carpetas:

## Backend
Solucion que se conforma por capas (proyectos) de la siguiente manera:

* **.Models**

    Aqui se encuentran las entidades que definen la aplicacion y DTOs relacionados a las mismas

* **.DAL** ``Data Access Layer (Capa de acceso de datos)``

    Aqui se encuentran las configuraciones de las entidades (relaciones con demas entidades, atributos de cada entidad a nivel de base de datos). Tambien se encuentra el DataContext del sistema, asi como las migraciones que se vayan desarrollando. De igual manera se encuentra las operaraciones CRUD a nivel generico y por cada entidad.

* **.BLL** ``Business Logic Layer (Capa de logica de negocios)``

    Aqui se encuentran los distintos servicios que pueda requerir el sistema asi como los mapeos que se requieran que hacer entre el sistema y los clientes

* **.API**

    Aqui se encuentra todo lo relacionado con la API, controladores, inicializacion del backend, etc.

### Colecciones

Las colecciones del consumo de distintos endpoints del API se encuentran en el directorio **.Collections**. Este no es un proyecto perteneciente a la solucion pero se considera fundamental para el funcionamiento de las pruebas correctas hacia el API.

## Frontend

La capa de aplicacion web se encuentra en el directorio **.Client**. Esta seria la capa que ve el usuario al interactuar con el sistema