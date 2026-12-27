using System.Runtime.CompilerServices;

// The canvas grid package implements the DataGrid family's internal context-host contract so the
// shared companion controls (pager, column picker, export, filters) bind to it through DataGridContext.
[assembly: InternalsVisibleTo("Flare.Components.Canvas")]
