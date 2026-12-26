//-----------------------------------------------------------------------
// <copyright file="Kontakte.cs" company="Lifeprojects.de">
//     Class: Kontakte
//     Copyright © Lifeprojects.de 2026
// </copyright>
//
// <author>Gerhard Ahrens - Lifeprojects.de</author>
// <email>Gerhard Ahrens@Lifeprojects.de</email>
// <date>22.12.2026</date>
//
// <summary>
// Klasse für Kontakte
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
    [DataTable("TAB_Kontakte")]
    public sealed partial class Kontakte
    {
        public Kontakte() { }

        public Kontakte(string vorname, string nachname)
        {
            this.Id = Guid.NewGuid();
            this.Vorname = vorname;
            this.Nachname1 = nachname;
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
        public string Anrede { get; set; }

        [PrintAttribute]
        [ExportAttribute]
        [TableColumn(SQLiteDataType.Text, 50)]
        public string Vorname { get; set; }

        [PrintAttribute]
        [ExportAttribute]
        [TableColumn(SQLiteDataType.Text, 50)]
        public string Nachname1 { get; set; }

        [PrintAttribute]
        [ExportAttribute]
        [TableColumn(SQLiteDataType.Text, 50)]
        public string Nachname2 { get; set; }

        [PrintAttribute]
        [ExportAttribute]
        [TableColumn(SQLiteDataType.Text, 250)]
        public string Description { get; set; }

        [TableColumn(SQLiteDataType.Text, 250)]
        public string KontaktInfo { get; set; }

        [TableColumn(SQLiteDataType.Text, 100)]
        public string Adresse1 { get; set; }

        [TableColumn(SQLiteDataType.Text, 100)]
        public string Adresse2 { get; set; }

        [TableColumn(SQLiteDataType.Text, 100)]
        public string Adresse3 { get; set; }

        [TableColumn(SQLiteDataType.Text, 10)]
        public string Land { get; set; }

        [TableColumn(SQLiteDataType.Text, 5)]
        public string Postleitzahl { get; set; }

        [TableColumn(SQLiteDataType.Text, 50)]
        public string Ort { get; set; }

        [TableColumn(SQLiteDataType.Text, 25)]
        public string Telefon { get; set; }

        [TableColumn(SQLiteDataType.Text, 25)]
        public string Telefax { get; set; }

        [TableColumn(SQLiteDataType.Text, 50)]
        public string EMail { get; set; }

        [TableColumn(SQLiteDataType.Text, 100)]
        public string Webseite { get; set; }

        [ColumnIndex("KontaktTyp","KontTyp",ListSortDirection.Ascending)]
        [TableColumn(SQLiteDataType.Integer)]
        public int KontaktTyp { get; set; }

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
