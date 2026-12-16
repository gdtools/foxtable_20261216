using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Foxtable.WinForm;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200017A RID: 378
	[EditorBrowsable(EditorBrowsableState.Never)]
	[ComVisible(true)]
	[o_00__("Strips")]
	public class StripCollection : IEnumerable<Strip>
	{
		// Token: 0x06001218 RID: 4632 RVA: 0x00080218 File Offset: 0x0007E418
		public StripCollection(Dictionary<string, ToolStrip> A_0, Foxtable.WinForm.Form A_1)
		{
			this.O0._Oo__OOO. = A_0;
			this.Oo.00O0Oooo000. = A_1;
		}

		/// <summary>
		/// 菜单数量
		/// </summary>
		// Token: 0x17000391 RID: 913
		// (get) Token: 0x06001219 RID: 4633 RVA: 0x0008022E File Offset: 0x0007E42E
		public int Count
		{
			get
			{
				return this.O0._Oo__OOO..Count;
			}
		}

		// Token: 0x17000392 RID: 914
		// (get) Token: 0x0600121A RID: 4634 RVA: 0x0008023C File Offset: 0x0007E43C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public Strip Item
		{
			get
			{
				List<string> list = new List<string>();
				list.AddRange(this.O0._Oo__OOO..Keys);
				return new Strip(this.O0._Oo__OOO.[list[index]], this.Oo.00O0Oooo000.);
			}
		}

		// Token: 0x17000393 RID: 915
		// (get) Token: 0x0600121B RID: 4635 RVA: 0x0008027D File Offset: 0x0007E47D
		[EditorBrowsable(EditorBrowsableState.Never)]
		public Strip Item
		{
			get
			{
				return new Strip(this.O0._Oo__OOO.[Name], this.Oo.00O0Oooo000.);
			}
		}

		// Token: 0x17000394 RID: 916
		[EditorBrowsable(EditorBrowsableState.Never)]
		public Strip this[object A_0]
		{
			get
			{
				int index = -1;
				Strip result;
				if (int.TryParse(A_0.ToString(), out index))
				{
					result = this.get_Item(index);
				}
				else
				{
					result = this.get_Item(A_0.ToString());
				}
				return result;
			}
		}

		/// <summary>
		/// 删除指定名称的菜单
		/// </summary>
		/// <param name="Name">菜单名</param>
		// Token: 0x0600121D RID: 4637 RVA: 0x000802D0 File Offset: 0x0007E4D0
		public void Remove(string Name)
		{
			if (this.O0._Oo__OOO..ContainsKey(Name))
			{
				ToolStrip toolStrip = this.O0._Oo__OOO.[Name];
				this.O0._Oo__OOO..Remove(Name);
				if (toolStrip.Parent != null)
				{
					toolStrip.Parent.Controls.Remove(toolStrip);
				}
				toolStrip.Dispose();
			}
		}

		/// <summary>
		/// 判断是否存在指定名称的菜单
		/// </summary>
		/// <param name="Name"></param>
		// Token: 0x0600121E RID: 4638 RVA: 0x00080324 File Offset: 0x0007E524
		public bool Contains(string Name)
		{
			return this.Oo.00O0Oooo000..O0_o_O.oOo..ContainsKey(Name);
		}

		/// <summary>
		/// 删除所有菜单
		/// </summary>
		// Token: 0x0600121F RID: 4639 RVA: 0x00080338 File Offset: 0x0007E538
		public void Clear()
		{
			try
			{
				foreach (ToolStrip toolStrip in this.O0._Oo__OOO..Values)
				{
					if (toolStrip.Parent != null)
					{
						toolStrip.Parent.Controls.Remove(toolStrip);
					}
					toolStrip.Dispose();
				}
			}
			finally
			{
				Dictionary<string, ToolStrip>.ValueCollection.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
			this.O0._Oo__OOO..Clear();
		}

		/// <summary>
		/// 增加菜单
		/// </summary>
		/// <param name="Name">菜单名</param>
		/// <param name="Type">菜单类型</param>
		/// <param name="Dock">停靠位置</param>
		// Token: 0x06001220 RID: 4640 RVA: 0x000803B4 File Offset: 0x0007E5B4
		public Strip Add(string Name, StripTypeEnum Type, DockStyle Dock = DockStyle.None)
		{
			ToolStrip toolStrip;
			switch (Type)
			{
			case StripTypeEnum.MainMenu:
				toolStrip = new MenuStrip();
				toolStrip.Dock = DockStyle.Top;
				break;
			case StripTypeEnum.ToolBar:
				toolStrip = new ToolStrip();
				if (Dock != DockStyle.None && Dock != DockStyle.Fill)
				{
					toolStrip.Dock = Dock;
				}
				else
				{
					toolStrip.Dock = DockStyle.Top;
				}
				break;
			case StripTypeEnum.StatusBar:
				toolStrip = new StatusStrip();
				toolStrip.Dock = DockStyle.Bottom;
				toolStrip.LayoutStyle = ToolStripLayoutStyle.HorizontalStackWithOverflow;
				((StatusStrip)toolStrip).SizingGrip = true;
				break;
			case StripTypeEnum.ContextMenu:
				toolStrip = new ContextMenuStrip();
				break;
			default:
				return null;
			}
			toolStrip.ItemClicked += this.Oo.00O0Oooo000..O.Oo0oO000O_o_.;
			if (Type != StripTypeEnum.ContextMenu)
			{
				this.Oo.00O0Oooo000..Pane.Controls.Add(toolStrip);
			}
			if (Operators.CompareString(this.Oo.00O0Oooo000..MenuTheme, "(none)", true) == 0)
			{
				toolStrip.RenderMode = ToolStripRenderMode.ManagerRenderMode;
				toolStrip.Renderer = O00O0_oo_.oO_0_O.0OoOo.();
			}
			else
			{
				Main.O0.oOO00..O_00_ooO_o_.O.(this.Oo.00O0Oooo000..MenuTheme, new object[]
				{
					toolStrip
				});
			}
			this.Oo.00O0Oooo000..O0_o_O.oOo..Add(Name, toolStrip);
			toolStrip.Name = Name;
			return this.Oo.00O0Oooo000..Strips[Name];
		}

		// Token: 0x06001221 RID: 4641 RVA: 0x000804E2 File Offset: 0x0007E6E2
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IEnumerator<Strip> GetEnumerator()
		{
			List<ToolStrip> list = new List<ToolStrip>();
			list.AddRange(this.O0._Oo__OOO..Values);
			return new O_Oo_(list, this.Oo.00O0Oooo000.);
		}

		// Token: 0x06001222 RID: 4642 RVA: 0x00080505 File Offset: 0x0007E705
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IEnumerator GetEnumerator1()
		{
			List<ToolStrip> list = new List<ToolStrip>();
			list.AddRange(this.O0._Oo__OOO..Values);
			return new O_Oo_(list, this.Oo.00O0Oooo000.);
		}

		// Token: 0x040006EE RID: 1774
		internal Dictionary<string, ToolStrip> <<EMPTY_NAME>>;

		// Token: 0x040006EF RID: 1775
		internal Foxtable.WinForm.Form <<EMPTY_NAME>>;
	}
}
