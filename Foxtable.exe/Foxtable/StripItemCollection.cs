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
	// Token: 0x0200017F RID: 383
	[EditorBrowsable(EditorBrowsableState.Never)]
	[o_00__("3221")]
	[ComVisible(true)]
	public class StripItemCollection : IEnumerable<StripItem>
	{
		// Token: 0x0600123B RID: 4667 RVA: 0x00080CDC File Offset: 0x0007EEDC
		public StripItemCollection(ToolStripItemCollection A_0, Foxtable.WinForm.Form A_1)
		{
			this.OOo.0_0OO. = A_0;
			this.OOo.0_0OO. = A_1;
		}

		/// <summary>
		/// 项目数量
		/// </summary>
		// Token: 0x1700039B RID: 923
		// (get) Token: 0x0600123C RID: 4668 RVA: 0x00080CF2 File Offset: 0x0007EEF2
		public int Count
		{
			get
			{
				return this.OOo.0_0OO..Count;
			}
		}

		// Token: 0x1700039C RID: 924
		// (get) Token: 0x0600123D RID: 4669 RVA: 0x00080CFF File Offset: 0x0007EEFF
		[EditorBrowsable(EditorBrowsableState.Never)]
		public StripItem Item
		{
			get
			{
				return new StripItem(this.OOo.0_0OO.[Index], this.OOo.0_0OO.);
			}
		}

		// Token: 0x1700039D RID: 925
		// (get) Token: 0x0600123E RID: 4670 RVA: 0x00080D18 File Offset: 0x0007EF18
		[EditorBrowsable(EditorBrowsableState.Never)]
		public StripItem Item
		{
			get
			{
				return new StripItem(this.OOo.0_0OO.[Name], this.OOo.0_0OO.);
			}
		}

		// Token: 0x1700039E RID: 926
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

		/// <summary>
		/// 判断是否存在指定名称的菜单项目
		/// </summary>
		/// <param name="Name">项目名称</param>
		// Token: 0x06001240 RID: 4672 RVA: 0x00080D6A File Offset: 0x0007EF6A
		public bool Contains(string Name)
		{
			return this.OOo.0_0OO..ContainsKey(Name);
		}

		/// <summary>
		/// 用于删除指定名称的菜单项目
		/// </summary>
		/// <param name="Name">项目名称</param>
		// Token: 0x06001241 RID: 4673 RVA: 0x00080D78 File Offset: 0x0007EF78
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

		/// <summary>
		/// 增加菜单项目
		/// </summary>
		/// <param name="Name">菜单项目名称</param>
		/// <param name="Text">菜单项目标题</param>
		/// <param name="ImageFile">图标文件</param>
		/// <param name="Type">菜单项目类型</param>
		/// <param name="Delimiter">是否在这个项目之前显示一个分割条</param>
		// Token: 0x06001242 RID: 4674 RVA: 0x00080DEC File Offset: 0x0007EFEC
		public StripItem Add(string Name, string Text, string ImageFile, StripItemTypeEnum Type, bool Delimiter = false)
		{
			ToolStripItem toolStripItem = this.OoOOo.o.(Name, Text, ImageFile, Type, Delimiter);
			this.OOo.0_0OO..Add(toolStripItem);
			return new StripItem(toolStripItem, this.OOo.0_0OO.);
		}

		// Token: 0x06001243 RID: 4675 RVA: 0x00080E20 File Offset: 0x0007F020
		public StripItem Insert(int Index, string Name, string Text, string ImageFile, StripItemTypeEnum Type, bool Delimiter = false)
		{
			ToolStripItem toolStripItem = this.OoOOo.o.(Name, Text, ImageFile, Type, Delimiter);
			this.OOo.0_0OO..Insert(Index, toolStripItem);
			return new StripItem(toolStripItem, this.OOo.0_0OO.);
		}

		// Token: 0x06001244 RID: 4676 RVA: 0x00080E58 File Offset: 0x0007F058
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

		/// <summary>
		/// 增加标准控件
		/// </summary>
		/// <param name="Name">项目名称</param>
		/// <param name="control">控件</param>
		// Token: 0x06001245 RID: 4677 RVA: 0x00080FA8 File Offset: 0x0007F1A8
		public StripItem AddControl(string Name, Foxtable.WinForm.Control control)
		{
			ToolStripControlHost toolStripControlHost = new ToolStripControlHost(control.BaseControl, Name);
			toolStripControlHost.AutoSize = false;
			toolStripControlHost.Visible = true;
			this.OOo.0_0OO..Add(toolStripControlHost);
			return new StripItem(toolStripControlHost, this.OOo.0_0OO.);
		}

		/// <summary>
		/// 插入标准控件
		/// </summary>
		/// <param name="Name">项目名称</param>
		/// <param name="control">控件</param>
		/// <param name="Index">插入位置</param>
		// Token: 0x06001246 RID: 4678 RVA: 0x00080FEC File Offset: 0x0007F1EC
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

		/// <summary>
		/// 清除所有菜单项目
		/// </summary>
		// Token: 0x06001247 RID: 4679 RVA: 0x00081040 File Offset: 0x0007F240
		public void Clear()
		{
			this.OOo.0_0OO..Clear();
		}

		// Token: 0x06001248 RID: 4680 RVA: 0x0008104D File Offset: 0x0007F24D
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IEnumerator<StripItem> GetEnumerator()
		{
			return new ooO(this.OOo.0_0OO., this.OOo.0_0OO.);
		}

		// Token: 0x06001249 RID: 4681 RVA: 0x00081060 File Offset: 0x0007F260
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IEnumerator GetEnumerator1()
		{
			return new ooO(this.OOo.0_0OO., this.OOo.0_0OO.);
		}

		// Token: 0x040006FE RID: 1790
		private ToolStripItemCollection <<EMPTY_NAME>>;

		// Token: 0x040006FF RID: 1791
		private Foxtable.WinForm.Form <<EMPTY_NAME>>;
	}
}
