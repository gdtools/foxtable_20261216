using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020001FF RID: 511
	[EditorBrowsable(EditorBrowsableState.Never)]
	[o_00__("A0087")]
	public class wGallery : wElement, O__O__OoO_
	{
		// Token: 0x0600186C RID: 6252 RVA: 0x0009FBBC File Offset: 0x0009DDBC
		internal wGallery(string A_0, string A_1, bool A_2, bool A_3) : base(A_0, A_1)
		{
			this.OO_o._OoO0. = new List<string>();
			this.OO_o._OoO0. = A_2;
			this.o_0_o0_O.O. = A_3;
		}

		// Token: 0x0600186D RID: 6253 RVA: 0x0009FBE0 File Offset: 0x0009DDE0
		public void AddImage(params string[] Images)
		{
			this.OO_o._OoO0..AddRange(Images);
		}

		// Token: 0x0600186E RID: 6254 RVA: 0x0009FBEE File Offset: 0x0009DDEE
		public void AddImage(List<string> Images)
		{
			this.OO_o._OoO0..AddRange(Images);
		}

		// Token: 0x1700055A RID: 1370
		// (get) Token: 0x0600186F RID: 6255 RVA: 0x0009FBFC File Offset: 0x0009DDFC
		// (set) Token: 0x06001870 RID: 6256 RVA: 0x0009FC04 File Offset: 0x0009DE04
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool Delete
		{
			get
			{
				return this.o.0o0oOo0__o_.;
			}
			set
			{
				this.o.0o0oOo0__o_. = value;
			}
		}

		// Token: 0x06001871 RID: 6257 RVA: 0x0009FC10 File Offset: 0x0009DE10
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void <<EMPTY_NAME>>(StringBuilder A_0, wui A_1)
		{
			A_0.Append(string.Concat(new string[]
			{
				"<div id='",
				base.ID,
				"' name='",
				base.ID,
				"' class='weui-gallery"
			}));
			if (Operators.CompareString(base.Class, "", true) > 0)
			{
				A_0.Append(" " + base.Class);
			}
			A_0.Append("'");
			if (!this.OO_o._OoO0.)
			{
				A_0.Append(" style='display:none'");
			}
			if (Operators.CompareString(base.Attribute, "", true) > 0)
			{
				A_0.Append(" " + base.Attribute);
			}
			if (this.o_0_o0_O.O.)
			{
				A_0.Append(" data-autohide");
			}
			string text = " data-images='";
			try
			{
				foreach (string str in this.OO_o._OoO0.)
				{
					text = text + str + "|";
				}
			}
			finally
			{
				List<string>.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
			A_0.Append(text.Trim(new char[]
			{
				'|'
			}) + "'");
			A_0.AppendLine(">");
			string str2 = "";
			if (this.OO_o._OoO0..Count > 0)
			{
				str2 = this.OO_o._OoO0.[0];
			}
			if (this.o.0o0oOo0__o_.)
			{
				A_0.AppendLine("<span class='weui-gallery__img delete' style='background-image: url(" + str2 + ");'></span>");
			}
			else
			{
				A_0.AppendLine("<span class='weui-gallery__img' style='background-image: url(" + str2 + ");'></span>");
			}
			if (this.o.0o0oOo0__o_.)
			{
				A_0.AppendLine("<div class='weui-gallery__opr'>");
				A_0.AppendLine("<a class='weui-gallery__del' href='javascript:; ' data-uid='" + this.OO_o._OoO0. + "'>");
				A_0.AppendLine("<i class='weui_icon_delete weui-icon_gallery-delete'></i>");
				A_0.AppendLine("</a>");
				A_0.AppendLine("</div>");
			}
			A_0.AppendLine("</div>");
		}

		// Token: 0x04000A38 RID: 2616
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000A39 RID: 2617
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000A3A RID: 2618
		private List<string> <<EMPTY_NAME>>;

		// Token: 0x04000A3B RID: 2619
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000A3C RID: 2620
		internal string <<EMPTY_NAME>>;
	}
}
