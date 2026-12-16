using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200021D RID: 541
	[EditorBrowsable(EditorBrowsableState.Never)]
	[o_00__("A0077")]
	public class wGrid : wElement, O__O__OoO_
	{
		/// <param name="ParentID">父容器的ID,如果是顶层对象，设置为""即可</param>
		/// <param name="ID">网格ID</param>
		// Token: 0x06001A27 RID: 6695 RVA: 0x000BA200 File Offset: 0x000B8400
		public wGrid(string A_0, string A_1) : base(A_0, A_1)
		{
			this.o.oo_O00oOo0. = new List<wGridCell>();
		}

		/// <summary>
		/// 添加单元格
		/// </summary>
		/// <param name="ID">单元格ID</param>
		/// <param name="Title">单元格文本</param>
		/// <param name="Image">单元格图片文件</param>
		/// <param name="href">可选参数，页面链接地址</param>
		// Token: 0x06001A28 RID: 6696 RVA: 0x000BA218 File Offset: 0x000B8418
		public wGridCell Add(string ID, string Title, string Image, string href)
		{
			wGridCell wGridCell = new wGridCell(base.ID, ID, Title, Image, href);
			this.o.oo_O00oOo0..Add(wGridCell);
			return wGridCell;
		}

		/// <summary>
		/// 添加单元格
		/// </summary>
		/// <param name="ID">单元格ID</param>
		/// <param name="Title">单元格文本</param>
		/// <param name="Image">单元格图片文件</param>
		// Token: 0x06001A29 RID: 6697 RVA: 0x000BA243 File Offset: 0x000B8443
		public wGridCell Add(string ID, string Title, string Image)
		{
			return this.Add(ID, Title, Image, "");
		}

		// Token: 0x06001A2A RID: 6698 RVA: 0x000BA254 File Offset: 0x000B8454
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void <<EMPTY_NAME>>(StringBuilder A_0, wui A_1)
		{
			if (Operators.CompareString(base.Class, "", true) > 0)
			{
				A_0.Append("<div class='weui_grids " + base.Class + "'");
			}
			else
			{
				A_0.Append("<div class='weui_grids'");
			}
			if (Operators.CompareString(base.Attribute, "", true) > 0)
			{
				A_0.Append(" " + base.Attribute);
			}
			A_0.AppendLine(">");
			try
			{
				foreach (wGridCell wGridCell in this.o.oo_O00oOo0.)
				{
					wGridCell.o.oo_O00oOo0.(A_0, A_1);
				}
			}
			finally
			{
				List<wGridCell>.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
			A_0.AppendLine("</div>");
		}

		// Token: 0x04000AFF RID: 2815
		private List<wGridCell> <<EMPTY_NAME>>;
	}
}
