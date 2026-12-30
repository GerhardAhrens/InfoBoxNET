//-----------------------------------------------------------------------
// <copyright file="KontakteView.cs" company="Lifeprojects.de">
//     Class: KontakteView
//     Copyright © Lifeprojects.de 2026
// </copyright>
//
// <author>Gerhard Ahrens - Lifeprojects.de</author>
// <email>Gerhard Ahrens@Lifeprojects.de</email>
// <date>23.12.2026</date>
//
// <summary>
// Klasse für 
// </summary>
//-----------------------------------------------------------------------

namespace InfoBoxNET.Model
{
    using System.Data.SQLite;
    using System.Diagnostics;

    [View("VW_Kontakte")]
    [ViewTable("TAB_Kontakte", "K")]
    [Join("TAB_KontaktTyp", "KT", "K.KontaktTyp = KT.Typ", JoinType.Left)]
    public sealed class KontakteView
    {

        [ViewColumn("K.Id")]
        public int Id { get; set; }

        [ViewColumn("K.Vorname")]
        public int Vorname { get; set; }

        [ViewColumn("K.Nachname1")]
        public int Nachname1 { get; set; }

        [ViewColumn("K.Description")]
        public string Description { get; set; }

        [ViewColumn("K.Schlagworte")]
        public string Schlagworte { get; set; }

        [ViewColumn("K.Telefon")]
        public string Telefon { get; set; }

        [ViewColumn("K.EMail")]
        public string EMail { get; set; }

        [ViewColumn("K.Website")]
        public string Website { get; set; }

        [ViewColumn("K.Postleitzahl")]
        public string Postleitzahl { get; set; }

        [ViewColumn("K.Ort")]
        public string Ort { get; set; }

        [ViewColumn("K.IsAktiv")]
        public bool IsAktiv { get; set; }

        [ViewColumn("KT.Title", "KontaktTypTitle")]
        public string KontaktTypTitle { get; set; }

    }
}
