//-----------------------------------------------------------------------
// <copyright file="ViewTableAttribute .cs" company="Lifeprojects.de">
//     Class: ViewTableAttribute
//     Copyright © Gerhard Ahrens, 2026
// </copyright>
//
// <author>Gerhard Ahrens - Lifeprojects.de</author>
// <email>development@lifeprojects.de</email>
// <date>04.12.2026</date>
//
// <summary>Class for ViewTableAttribute</summary>
//-----------------------------------------------------------------------

namespace System.Data.SQLite
{
    using System;

    [AttributeUsage(AttributeTargets.Class)]
    public sealed class ViewTableAttribute : Attribute
    {
        public ViewTableAttribute(string name, string alias)
        {
            this.Name = name;
            this.Alias = alias;
        }

        public string Name { get; }
        public string Alias { get; }
    }
}
