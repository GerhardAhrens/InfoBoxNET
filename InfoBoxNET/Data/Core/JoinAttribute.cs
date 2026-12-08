//-----------------------------------------------------------------------
// <copyright file="JoinAttribute .cs" company="Lifeprojects.de">
//     Class: JoinAttribute
//     Copyright © Gerhard Ahrens, 2026
// </copyright>
//
// <author>Gerhard Ahrens - Lifeprojects.de</author>
// <email>development@lifeprojects.de</email>
// <date>04.12.2026</date>
//
// <summary>Class for JoinAttribute</summary>
//-----------------------------------------------------------------------

namespace System.Data.SQLite
{
    using System;

    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
    public class JoinAttribute : Attribute
    {
        public string Table { get; }
        public string Alias { get; }
        public string On { get; }
        public JoinType Type { get; }

        public JoinAttribute(string table, string alias, string on, JoinType type = JoinType.Left)
        {
            Table = table;
            Alias = alias;
            On = on;
            Type = type;
        }
    }

    public enum JoinType
    {
        Inner,
        Left,
        Right,
        Full
    }
}
