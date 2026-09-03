# KanbanWPF · Gestión visual de tareas en C#

Aplicación de escritorio para organizar tareas con un tablero Kanban. El proyecto está desarrollado con **C#**, **WPF** y **XAML**, y refleja patrones habituales de una aplicación de gestión interna: estados, prioridades, visualización de datos e informes.

## Funcionalidades

- Gestión de tareas en cuatro estados: pendiente, en proceso, completado y bloqueado.
- Alta de tareas y movimiento entre columnas mediante arrastrar y soltar.
- Prioridades y fecha de vencimiento.
- Interfaz XAML compuesta por ventanas y controles reutilizables.
- Tabla de seguimiento con `DataGrid`.
- Informe visual del estado de las tareas con filtros por prioridad y gráficos.
- Persistencia prevista con SQL Server mediante `System.Data.SqlClient`.

## Tecnologías

- C# / .NET 6 para Windows
- WPF y XAML
- `INotifyPropertyChanged` y `ObservableCollection` para actualizar la interfaz mediante bindings
- SQL Server / `System.Data.SqlClient`

## Arquitectura

El proyecto separa el modelo de las tareas, la lógica de estado y los controles visuales. Las colecciones observables y la notificación de cambios permiten que la UI se sincronice con los datos. Como siguiente evolución, el proyecto puede migrar los eventos de interfaz a comandos para completar el patrón MVVM.

## Ejecución

1. Clona el repositorio.
2. Abre `KanbanWPF.sln` con Visual Studio 2022 o posterior.
3. Restaura paquetes NuGet y ejecuta el proyecto.

## Contexto de portfolio

Proyecto realizado como práctica de Desarrollo de Interfaces en el CFGS de Desarrollo de Aplicaciones Multiplataforma. Está orientado a demostrar desarrollo de aplicaciones de escritorio, gestión de procesos y visualización de información.

## Próximas mejoras

- Aplicar MVVM completo con `ICommand`.
- Repositorio SQL Server con consultas parametrizadas.
- Filtros de búsqueda y exportación de informes.
- Pruebas unitarias para la lógica de negocio.
