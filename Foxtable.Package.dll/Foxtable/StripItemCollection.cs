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
	// Token: 0x02000172 RID: 370
	[o_00__("3221")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[ComVisible(true)]
	public class StripItemCollection : IEnumerable<StripItem>
	{
		// Token: 0x06001135 RID: 4405 RVA: 0x0006B8A8 File Offset: 0x00069AA8
		public StripItemCollection(ToolStripItemCollection A_0, Foxtable.WinForm.Form A_1)
		{
			this.OOo.0_0OO. = A_0;
			this.OOo.0_0OO. = A_1;
		}

		// Token: 0x1700039A RID: 922
		// (get) Token: 0x06001136 RID: 4406 RVA: 0x0006B8BE File Offset: 0x00069ABE
		public int Count
		{
			get
			{
				return this.OOo.0_0OO..Count;
			}
		}

		// Token: 0x1700039B RID: 923
		// (get) Token: 0x06001137 RID: 4407 RVA: 0x0006B8CB File Offset: 0x00069ACB
		[EditorBrowsable(EditorBrowsableState.Never)]
		public StripItem Item
		{
			get
			{
				return new StripItem(this.OOo.0_0OO.[Index], this.OOo.0_0OO.);
			}
		}

		// Token: 0x1700039C RID: 924
		// (get) Token: 0x06001138 RID: 4408 RVA: 0x0006B8E4 File Offset: 0x00069AE4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public StripItem Item
		{
			get
			{
				return new StripItem(this.OOo.0_0OO.[Name], this.OOo.0_0OO.);
			}
		}

		// Token: 0x1700039D RID: 925
		[EditorBrowsable(EditorBrowsableState.Never)]
		public StripItem this[object A_0]
		{
			get
			{
				int index = -1;
				StripItem result;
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

		// Token: 0x0600113A RID: 4410 RVA: 0x0006B936 File Offset: 0x00069B36
		public bool Contains(string Name)
		{
			return this.OOo.0_0OO..ContainsKey(Name);
		}

		// Token: 0x0600113B RID: 4411 RVA: 0x0006B944 File Offset: 0x00069B44
		public void Remove(string Name)
		{
			try
			{
				foreach (object obj in this.OOo.0_0OO.)
				{
					ToolStripItem toolStripItem = (ToolStripItem)obj;
					if (Operators.CompareString(toolStripItem.Name, Name, true) == 0)
					{
						this.OOo.0_0OO..Remove(toolStripItem);
						break;
					}
				}
			}
			finally
			{
				IEnumerator enumerator;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
		}

		// Token: 0x0600113C RID: 4412 RVA: 0x0006B9B8 File Offset: 0x00069BB8
		public StripItem Add(string Name, string Text, string ImageFile, StripItemTypeEnum Type, bool Delimiter = false)
		{
			ToolStripItem toolStripItem = this.OoOOo.o.(Name, Text, ImageFile, Type, Delimiter);
			this.OOo.0_0OO..Add(toolStripItem);
			return new StripItem(toolStripItem, this.OOo.0_0OO.);
		}

		// Token: 0x0600113D RID: 4413 RVA: 0x0006B9EC File Offset: 0x00069BEC
		public StripItem Insert(int Index, string Name, string Text, string ImageFile, StripItemTypeEnum Type, bool Delimiter = false)
		{
			ToolStripItem toolStripItem = this.OoOOo.o.(Name, Text, ImageFile, Type, Delimiter);
			this.OOo.0_0OO..Insert(Index, toolStripItem);
			return new StripItem(toolStripItem, this.OOo.0_0OO.);
		}

		// Token: 0x0600113E RID: 4414 RVA: 0x0006BA24 File Offset: 0x00069C24
		private ToolStripItem <<EMPTY_NAME>>(string A_0, string A_1, string A_2, StripItemTypeEnum A_3, bool A_4 = false)
		{
			ToolStripItem toolStripItem = null;
			switch (A_3)
			{
			case StripItemTypeEnum.MenuItem:
				toolStripItem = new ToolStripMenuItem();
				break;
			case StripItemTypeEnum.Button:
				toolStripItem = new ToolStripButton();
				toolStripItem.DisplayStyle = ToolStripItemDisplayStyle.Image;
				break;
			case StripItemTypeEnum.Label:
				toolStripItem = new ToolStripLabel();
				break;
			case StripItemTypeEnum.SplitButton:
				toolStripItem = new ToolStripSplitButton();
				toolStripItem.DisplayStyle = ToolStripItemDisplayStyle.Image;
				break;
			case StripItemTypeEnum.TextBox:
				toolStripItem = new ToolStripTextBox();
				break;
			case StripItemTypeEnum.ComboBox:
				toolStripItem = new ToolStripComboBox();
				break;
			case StripItemTypeEnum.Separator:
				toolStripItem = new ToolStripSeparator();
				break;
			}
			toolStripItem.Name = A_0;
			toolStripItem.Text = A_1;
			toolStripItem.Image = OO_00oOO.GetImage(A_2);
			if (A_4)
			{
				this.OOo.0_0OO..Add(new ToolStripSeparator());
			}
			if (this.OOo.0_0OO. != null)
			{
				if (A_3 == StripItemTypeEnum.MenuItem)
				{
					((ToolStripDropDownMenu)((ToolStripMenuItem)toolStripItem).DropDown).ItemClicked += this.OOo.0_0OO..O.Oo0oO000O_o_.;
				}
				if (A_3 == StripItemTypeEnum.SplitButton)
				{
					((ToolStripDropDownMenu)((ToolStripSplitButton)toolStripItem).DropDown).ItemClicked += this.OOo.0_0OO..O.Oo0oO000O_o_.;
				}
				toolStripItem.MouseEnter += this.OOo.0_0OO..o__00O._0.;
				toolStripItem.MouseLeave += this.OOo.0_0OO..Oo_0o_O_0o.O.;
				toolStripItem.MouseHover += this.OOo.0_0OO..O__ooOOo.oO00.;
			}
			return toolStripItem;
		}

		// Token: 0x0600113F RID: 4415 RVA: 0x0006BB74 File Offset: 0x00069D74
		public StripItem AddControl(string Name, Foxtable.WinForm.Control control)
		{
			ToolStripControlHost toolStripControlHost = new ToolStripControlHost(control.BaseControl, Name);
			toolStripControlHost.AutoSize = false;
			toolStripControlHost.Visible = true;
			this.OOo.0_0OO..Add(toolStripControlHost);
			return new StripItem(toolStripControlHost, this.OOo.0_0OO.);
		}

		// Token: 0x06001140 RID: 4416 RVA: 0x0006BBB8 File Offset: 0x00069DB8
		public StripItem InsertControl(string Name, Foxtable.WinForm.Control control, int Index)
		{
			ToolStripControlHost toolStripControlHost = new ToolStripControlHost(control.BaseControl, Name);
			toolStripControlHost.AutoSize = false;
			toolStripControlHost.Visible = true;
			if (Index < 0)
			{
				this.OOo.0_0OO..Add(toolStripControlHost);
			}
			else
			{
				this.OOo.0_0OO..Insert(Index, toolStripControlHost);
			}
			return new StripItem(toolStripControlHost, this.OOo.0_0OO.);
		}

		// Token: 0x06001141 RID: 4417 RVA: 0x0006BC0C File Offset: 0x00069E0C
		public void Clear()
		{
			this.OOo.0_0OO..Clear();
		}

		// Token: 0x06001142 RID: 4418 RVA: 0x0006BC19 File Offset: 0x00069E19
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IEnumerator<StripItem> GetEnumerator()
		{
			return new ooO(this.OOo.0_0OO., this.OOo.0_0OO.);
		}

		// Token: 0x06001143 RID: 4419 RVA: 0x0006BC2C File Offset: 0x00069E2C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IEnumerator GetEnumerator1()
		{
			return new ooO(this.OOo.0_0OO., this.OOo.0_0OO.);
		}

		// Token: 0x0400068A RID: 1674
		private ToolStripItemCollection <<EMPTY_NAME>>;

		// Token: 0x0400068B RID: 1675
		private Foxtable.WinForm.Form <<EMPTY_NAME>>;
	}
}
