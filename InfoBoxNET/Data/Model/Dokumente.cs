//-----------------------------------------------------------------------
// <copyright file="Dokumente.cs" company="Lifeprojects.de">
//     Class: Dokumente
//     Copyright © Lifeprojects.de 2026
// </copyright>
//
// <author>Gerhard Ahrens - Lifeprojects.de</author>
// <email>Gerhard Ahrens@Lifeprojects.de</email>
// <date>22.12.2026</date>
//
// <summary>
// Klasse für Dokumente
// </summary>
//-----------------------------------------------------------------------

namespace InfoBoxNET.Model
{
    using System;
    using System.ComponentModel;
    using System.Data.SQLite;
    using System.Diagnostics;
    using System.Text.Json.Serialization;

    using InfoBoxNET.Data;

    [DebuggerDisplay("{this.FullName}")]
    [DataTable("TAB_Dokumente")]
    public sealed partial class Dokumente
    {
        public Dokumente() { }

        public Dokumente(string title, int dokumentTyp)
        {
            this.Id = Guid.NewGuid();

            this.IsAktiv = true;
            this.CreatedBy = UserInfo.TS().CurrentUser;
            this.CreatedOn = UserInfo.TS().CurrentTime;
        }

        [PrimaryKey]
        [TableColumn(SQLiteDataType.Guid)]
        public Guid Id { get; set; }

        [PrintAttribute]
        [ExportAttribute]
        [TableColumn(SQLiteDataType.Text, 50)]
        public string Title { get; set; }

        [PrintAttribute]
        [ExportAttribute]
        [TableColumn(SQLiteDataType.Text, 250)]
        public string Description { get; set; }

        [TableColumn(SQLiteDataType.Text, 250)]
        public string DokumentInfo { get; set; }

        [ColumnIndex("DokumentTyp","DocTyp",ListSortDirection.Ascending)]
        [TableColumn(SQLiteDataType.Integer)]
        public int DokumentTyp { get; set; }

        [TableColumn(SQLiteDataType.Text, 250)]
        public string Schlagworte { get; set; }

        [JsonIgnore]
        public byte[] Photo { get; set; }

        [TableColumn(SQLiteDataType.Boolean)]
        public bool IsAktiv { get; set; }

        [TableColumn(SQLiteDataType.Text, 50)]
        public string CreatedBy { get; set; }

        [TableColumn(SQLiteDataType.DateTime)]
        public DateTime CreatedOn { get; set; }

        [TableColumn(SQLiteDataType.Text, 50)]
        public string ModifiedBy { get; set; }

        [TableColumn(SQLiteDataType.DateTime)]
        public DateTime ModifiedOn { get; set; }

    }
}
