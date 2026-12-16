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
	// Token: 0x0200016D RID: 365
	[EditorBrowsable(EditorBrowsableState.Never)]
	[ComVisible(true)]
	[o_00__("Strips")]
	public class StripCollection : IEnumerable<Strip>
	{
		// Token: 0x06001112 RID: 4370 RVA: 0x0006ADE4 File Offset: 0x00068FE4
		public StripCollection(Dictionary<string, ToolStrip> A_0, Foxtable.WinForm.Form A_1)
		{
			this.O0._Oo__OOO. = A_0;
			this.Oo.00O0Oooo000. = A_1;
		}

		// Token: 0x17000390 RID: 912
		// (get) Token: 0x06001113 RID: 4371 RVA: 0x0006ADFA File Offset: 0x00068FFA
		public int Count
		{
			get
			{
				return this.O0._Oo__OOO..Count;
			}
		}

		// Token: 0x17000391 RID: 913
		// (get) Token: 0x06001114 RID: 4372 RVA: 0x0006AE08 File Offset: 0x00069008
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

		// Token: 0x17000392 RID: 914
		// (get) Token: 0x06001115 RID: 4373 RVA: 0x0006AE49 File Offset: 0x00069049
		[EditorBrowsable(EditorBrowsableState.Never)]
		public Strip Item
		{
			get
			{
				return new Strip(this.O0._Oo__OOO.[Name], this.Oo.00O0Oooo000.);
			}
		}

		// Token: 0x17000393 RID: 915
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

		// Token: 0x06001117 RID: 4375 RVA: 0x0006AE9C File Offset: 0x0006909C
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

		// Token: 0x06001118 RID: 4376 RVA: 0x0006AEF0 File Offset: 0x000690F0
		public bool Contains(string Name)
		{
			return this.Oo.00O0Oooo000..O0_o_O.oOo..ContainsKey(Name);
		}

		// Token: 0x06001119 RID: 4377 RVA: 0x0006AF04 File Offset: 0x00069104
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

		// Token: 0x0600111A RID: 4378 RVA: 0x0006AF80 File Offset: 0x00069180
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

		// Token: 0x0600111B RID: 4379 RVA: 0x0006B0AE File Offset: 0x000692AE
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IEnumerator<Strip> GetEnumerator()
		{
			List<ToolStrip> list = new List<ToolStrip>();
			list.AddRange(this.O0._Oo__OOO..Values);
			return new O_Oo_(list, this.Oo.00O0Oooo000.);
		}

		// Token: 0x0600111C RID: 4380 RVA: 0x0006B0D1 File Offset: 0x000692D1
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IEnumerator GetEnumerator1()
		{
			List<ToolStrip> list = new List<ToolStrip>();
			list.AddRange(this.O0._Oo__OOO..Values);
			return new O_Oo_(list, this.Oo.00O0Oooo000.);
		}

		// Token: 0x0400067A RID: 1658
		internal Dictionary<string, ToolStrip> <<EMPTY_NAME>>;

		// Token: 0x0400067B RID: 1659
		internal Foxtable.WinForm.Form <<EMPTY_NAME>>;
	}
}
