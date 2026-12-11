//-----------------------------------------------------------------------
// <copyright file="Inventar.cs" company="Lifeprojects.de">
//     Class: Inventar
//     Copyright © Lifeprojects.de 2025
// </copyright>
//
// <author>Gerhard Ahrens - Lifeprojects.de</author>
// <email>Gerhard Ahrens@Lifeprojects.de</email>
// <date>22.05.2025 08:36:58</date>
//
// <summary>
// Klasse für 
// </summary>
//-----------------------------------------------------------------------

namespace InfoBoxNET.Model
{
    using System.Data.SQLite;
    using System.Diagnostics;

    [DebuggerDisplay("{this.FullName}")]
    [View("VW_Inventar")]
    [ViewTable("TAB_Inventar", "I")]
    [Join("TAB_InventarTyp", "IT", "I.InventarTyp = IT.Typ", JoinType.Left)]
    [Join("TAB_VerkaeuferTyp", "VT", "I.VerkauftTyp = VT.Typ", JoinType.Left)]
    public sealed class InventarsView
    {

        [ViewColumn("I.Id")]
        public int Id { get; set; }

        [ViewColumn("I.Title")]
        public int Title { get; set; }

        [ViewColumn("I.Description")]
        public string Description { get; set; }

        [ViewColumn("I.KaufBetrag")]
        public string KaufBetrag { get; set; }

        [ViewColumn("I.GekauftAm")]
        public string GekauftAm { get; set; }

        [ViewColumn("I.Ablageort")]
        public string Ablageort { get; set; }
        
        [ViewColumn("I.Schlagworte")]
        public string Schlagworte { get; set; }

        [ViewColumn("I.IsAktiv")]
        public bool IsAktiv { get; set; }

        [ViewColumn("IT.Title", "InventarTypTitle")]
        public string InventarTypTitle { get; set; }

        [ViewColumn("VT.Title", "VerkaeuferTypTitle")]
        public string VerkaeuferTypTitle { get; set; }
    }
}
