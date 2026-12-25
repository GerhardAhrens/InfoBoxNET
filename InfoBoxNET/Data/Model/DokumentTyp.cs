//-----------------------------------------------------------------------
// <copyright file="DokumentTyp.cs" company="Lifeprojects.de">
//     Class: DokumentTyp
//     Copyright © Lifeprojects.de 2026
// </copyright>
//
// <author>Gerhard Ahrens - Lifeprojects.de</author>
// <email>Gerhard Ahrens@Lifeprojects.de</email>
// <date>22.12.2026</date>
//
// <summary>
// Model Klasse für Dokument Typen
// </summary>
//-----------------------------------------------------------------------

namespace InfoBoxNET.Model
{
    using System;
    using System.Data.SQLite;
    using System.Diagnostics;

    [DataTable("TAB_DokumentTyp")]
    public sealed partial class DokumentTyp
    {
        public DokumentTyp()
        {
            this.Id = Guid.NewGuid();
            this.CreatedBy = UserInfo.TS().CurrentUser;
            this.CreatedOn = UserInfo.TS().CurrentTime;
        }

        public DokumentTyp(string name, int typ)
        {
            this.Id = Guid.NewGuid();
            this.Title = name;
            this.Typ = typ;
            this.IsAktiv = true;
            this.CreatedBy = UserInfo.TS().CurrentUser;
            this.CreatedOn = UserInfo.TS().CurrentTime;
        }

        [PrimaryKey]
        [TableColumn(SQLiteDataType.Guid)]
        public Guid Id { get; private set; }

        [TableColumn(SQLiteDataType.Text, 50)]
        public string Title { get; set; }

        [TableColumn(SQLiteDataType.VarChar, 250)]
        public string Description { get; set; }

        [TableColumn(SQLiteDataType.Integer)]
        public int Typ { get; set; }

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
