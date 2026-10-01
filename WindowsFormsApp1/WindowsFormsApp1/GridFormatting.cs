using System;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    /// <summary>
    /// Shared DataGridView layout rules so every grid in the app wraps long
    /// cells the same way and sizes the well-known hospital columns alike.
    /// </summary>
    internal static class GridFormatting
    {
        public static void ApplyWrapping(DataGridView grid)
        {
            grid.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            grid.RowsDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        /// <summary>
        /// Wrapping plus the sizing used for patient/visit listings: tight
        /// numeric and date columns, content-sized names, filled test lists.
        /// </summary>
        public static void ApplyVisitLayout(DataGridView grid)
        {
            ApplyWrapping(grid);

            SizeToContent(grid, "VisitID", 40);
            SizeToContent(grid, "VisitDate", 90);
            SizeToContent(grid, "Age", 40);
            SizeToContent(grid, "Gender", 60);

            SizeToDisplayedContent(grid, "PatientName", 100);
            SizeToDisplayedContent(grid, "Name", 100);

            FillRemainingSpace(grid, "Tests", 120);
            FillRemainingSpace(grid, "TestName", 120);
        }

        public static void SizeToContent(DataGridView grid, string columnName, int minimumWidth)
        {
            DataGridViewColumn column = FindColumn(grid, columnName);
            if (column == null)
                return;

            column.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            column.MinimumWidth = Math.Max(minimumWidth, 30);
            column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            column.FillWeight = 10;
        }

        public static void SizeToDisplayedContent(DataGridView grid, string columnName, int minimumWidth)
        {
            DataGridViewColumn column = FindColumn(grid, columnName);
            if (column == null)
                return;

            column.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
            column.MinimumWidth = minimumWidth;
            column.FillWeight = 40;
        }

        public static void FillRemainingSpace(DataGridView grid, string columnName, int minimumWidth)
        {
            DataGridViewColumn column = FindColumn(grid, columnName);
            if (column == null)
                return;

            column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            column.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            column.MinimumWidth = minimumWidth;
            column.FillWeight = 200;
        }

        private static DataGridViewColumn FindColumn(DataGridView grid, string columnName)
        {
            return grid.Columns.Contains(columnName) ? grid.Columns[columnName] : null;
        }
    }
}
