using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WJP.Common.Enums
{
    /// <summary>
    /// Containst information about User role.
    /// <para>1 - Moderator - Access to modify blog post</para>
    /// <para>2 - Owner - Access to statistics, subscriber list etc.</para>
    /// <para>3 - Administrator - Access to Logs, Post restore, IP List</para>
    /// </summary>
    [Flags]
    public enum Role : int
    {
        Moderator = 1,
        Owner = 2,
        Administrator = 4
    }

    [Flags]
    public enum PostType : int
    {
        [Description("Harcerstwo")]
        Scouting = 1,
        [Description("Motywacja")]
        Motivation = 2,
        [Description("Planowanie")]
        Plans = 4,
        [Description("Europa")]
        Europe = 8,
        [Description("Ameryka Północna")]
        NorthAmerica = 16
    }
}
