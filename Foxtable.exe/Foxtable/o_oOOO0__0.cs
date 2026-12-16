using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Foxtable.WinForm;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200017C RID: 380
	[ComVisible(true)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class o_oOOO0__0
	{
		// Token: 0x06001231 RID: 4657 RVA: 0x00080635 File Offset: 0x0007E835
		internal o_oOOO0__0(string A_0, Foxtable.WinForm.Form A_1)
		{
			this.O0._Oo__OOO. = new Dictionary<string, ToolStrip>();
			this.O0._Oo__OOO. = new Stack<o_oOOO0__0.o_o0o_0oOo0>();
			this.ooO0.o. = "(default)";
			this.O0._Oo__OOO. = A_0;
			this.O0._Oo__OOO. = A_1;
		}

		// Token: 0x06001232 RID: 4658 RVA: 0x0008066C File Offset: 0x0007E86C
		internal void <<EMPTY_NAME>>()
		{
			if (this.O0._Oo__OOO. != null && Operators.CompareString(this.O0._Oo__OOO..Trim(), "", true) != 0)
			{
				string[] array = this.O0._Oo__OOO..Split(new char[]
				{
					'\f'
				});
				ToolStripItemCollection toolStripItemCollection = null;
				ToolStripItem toolStripItem = null;
				int num = array.Length - 1;
				for (int i = 0; i <= num; i++)
				{
					string text = array[i];
					if (Operators.CompareString(text, "Inner", true) == 0)
					{
						if (toolStripItem != null)
						{
							this.O0._Oo__OOO..Push(new o_oOOO0__0.o_o0o_0oOo0(toolStripItem, toolStripItemCollection));
							toolStripItemCollection = ((ToolStripDropDownItem)toolStripItem).DropDownItems;
						}
					}
					else if (Operators.CompareString(text, "Outer", true) == 0)
					{
						if (this.O0._Oo__OOO..Count > 0)
						{
							o_oOOO0__0.o_o0o_0oOo0 o_o0o_0oOo = this.O0._Oo__OOO..Pop();
							toolStripItem = o_o0o_0oOo.O0._Oo__OOO.;
							toolStripItemCollection = o_o0o_0oOo.O0._Oo__OOO.;
						}
					}
					else
					{
						object obj;
						if (text.StartsWith("\t"))
						{
							obj = new FormMenuProperty();
						}
						else
						{
							obj = new FormMenuItemProperty();
						}
						text = text.Trim(new char[]
						{
							'\t'
						});
						O__OO0__O.oO_OO0.OOoOO.(RuntimeHelpers.GetObjectValue(obj), text, '\t');
						if (obj is FormMenuProperty)
						{
							FormMenuProperty formMenuProperty = (FormMenuProperty)obj;
							ToolStrip toolStrip = null;
							switch (formMenuProperty.Type)
							{
							case StripTypeEnum2.主菜单:
								toolStrip = new MenuStrip();
								toolStrip.Dock = DockStyle.Top;
								break;
							case StripTypeEnum2.工具栏:
								toolStrip = new ToolStrip();
								break;
							case StripTypeEnum2.状态栏:
								toolStrip = new StatusStrip();
								toolStrip.Dock = DockStyle.Bottom;
								toolStrip.LayoutStyle = ToolStripLayoutStyle.HorizontalStackWithOverflow;
								((StatusStrip)toolStrip).SizingGrip = true;
								break;
							case StripTypeEnum2.快捷菜单:
								toolStrip = new ContextMenuStrip();
								break;
							}
							if (this.O0._Oo__OOO. != null)
							{
								this.ooO0.o. = this.O0._Oo__OOO..MenuTheme;
							}
							if (Operators.CompareString(formMenuProperty.Theme, "(none)", true) == 0 || (Operators.CompareString(formMenuProperty.Theme, "(default)", true) == 0 && Operators.CompareString(this.ooO0.o., "(none)", true) == 0))
							{
								toolStrip.RenderMode = ToolStripRenderMode.ManagerRenderMode;
								toolStrip.Renderer = O00O0_oo_.oO_0_O.0OoOo.();
							}
							else if (Operators.CompareString(formMenuProperty.Theme, "(default)", true) != 0)
							{
								Main.O0.oOO00..O_00_ooO_o_.O.(formMenuProperty.Theme, new object[]
								{
									toolStrip
								});
							}
							else
							{
								Main.O0.oOO00..O_00_ooO_o_.O.(this.ooO0.o., new object[]
								{
									toolStrip
								});
							}
							toolStrip.Name = formMenuProperty.Name;
							toolStrip.ImageScalingSize = formMenuProperty.ImageSize;
							toolStrip.Enabled = formMenuProperty.Enabeld;
							toolStrip.Visible = formMenuProperty.Visible;
							if (formMenuProperty.Type == StripTypeEnum2.工具栏)
							{
								toolStrip.Dock = formMenuProperty.Dock;
							}
							toolStripItemCollection = toolStrip.Items;
							toolStripItem = null;
							this.O0._Oo__OOO..Add(toolStrip.Name, toolStrip);
							if (this.O0._Oo__OOO. != null)
							{
								toolStrip.ItemClicked += this.O0._Oo__OOO..O.Oo0oO000O_o_.;
							}
						}
						else
						{
							FormMenuItemProperty formMenuItemProperty = (FormMenuItemProperty)obj;
							ToolStripItem toolStripItem2 = null;
							switch (formMenuItemProperty.Type)
							{
							case StripItemTypeEnum.MenuItem:
							{
								toolStripItem2 = new ToolStripMenuItem();
								ToolStripMenuItem toolStripMenuItem = (ToolStripMenuItem)toolStripItem2;
								toolStripMenuItem.Checked = formMenuItemProperty.Checked;
								toolStripMenuItem.ShortcutKeys = formMenuItemProperty.ShortcutKeys;
								if (this.O0._Oo__OOO. != null)
								{
									((ToolStripDropDownMenu)toolStripMenuItem.DropDown).ItemClicked += this.O0._Oo__OOO..O.Oo0oO000O_o_.;
								}
								break;
							}
							case StripItemTypeEnum.Button:
								toolStripItem2 = new ToolStripButton();
								((ToolStripButton)toolStripItem2).Checked = formMenuItemProperty.Checked;
								break;
							case StripItemTypeEnum.Label:
								toolStripItem2 = new ToolStripLabel();
								break;
							case StripItemTypeEnum.SplitButton:
								toolStripItem2 = new ToolStripSplitButton();
								if (this.O0._Oo__OOO. != null)
								{
									((ToolStripDropDownMenu)((ToolStripSplitButton)toolStripItem2).DropDown).ItemClicked += this.O0._Oo__OOO..O.Oo0oO000O_o_.;
									((ToolStripDropDownMenu)((ToolStripSplitButton)toolStripItem2).DropDown).Name = formMenuItemProperty.Name;
								}
								break;
							case StripItemTypeEnum.TextBox:
								toolStripItem2 = new ToolStripTextBox();
								break;
							case StripItemTypeEnum.ComboBox:
								toolStripItem2 = new ToolStripComboBox();
								if (Operators.CompareString(formMenuItemProperty.ComboList, "", true) > 0)
								{
									((ToolStripComboBox)toolStripItem2).Items.AddRange(formMenuItemProperty.ComboList.Split(new char[]
									{
										'|'
									}));
								}
								break;
							case StripItemTypeEnum.Separator:
								toolStripItem2 = new ToolStripSeparator();
								break;
							}
							toolStripItem2.Name = formMenuItemProperty.Name;
							toolStripItem2.Alignment = formMenuItemProperty.Alignment;
							toolStripItem2.Enabled = formMenuItemProperty.Enabeld;
							toolStripItem2.Visible = formMenuItemProperty.Visible;
							if (formMenuItemProperty.Type != StripItemTypeEnum.Separator)
							{
								toolStripItem2.Text = formMenuItemProperty.Text;
								toolStripItem2.ToolTipText = formMenuItemProperty.ToolTipText;
								if (Operators.CompareString(formMenuItemProperty.ImageFile, "", true) > 0)
								{
									toolStripItem2.Image = OO_00oOO.GetImage(formMenuItemProperty.ImageFile);
								}
							}
							if (formMenuItemProperty.Type == StripItemTypeEnum.Button || formMenuItemProperty.Type == StripItemTypeEnum.SplitButton)
							{
								if (!formMenuItemProperty.DisplayText)
								{
									toolStripItem2.DisplayStyle = ToolStripItemDisplayStyle.Image;
								}
								else
								{
									toolStripItem2.DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
								}
								if (formMenuItemProperty.TextPosition == TextPositionEnum.Right)
								{
									toolStripItem2.TextImageRelation = TextImageRelation.ImageBeforeText;
								}
								else
								{
									toolStripItem2.TextImageRelation = TextImageRelation.ImageAboveText;
								}
							}
							if (this.O0._Oo__OOO. != null)
							{
								toolStripItem2.MouseEnter += this.O0._Oo__OOO..o__00O._0.;
								toolStripItem2.MouseLeave += this.O0._Oo__OOO..Oo_0o_O_0o.O.;
								toolStripItem2.MouseHover += this.O0._Oo__OOO..O__ooOOo.oO00.;
							}
							toolStripItemCollection.Add(toolStripItem2);
							toolStripItem = toolStripItem2;
						}
					}
				}
			}
		}

		// Token: 0x040006F3 RID: 1779
		private string <<EMPTY_NAME>>;

		// Token: 0x040006F4 RID: 1780
		private Foxtable.WinForm.Form <<EMPTY_NAME>>;

		// Token: 0x040006F5 RID: 1781
		internal Dictionary<string, ToolStrip> <<EMPTY_NAME>>;

		// Token: 0x040006F6 RID: 1782
		private Stack<o_oOOO0__0.o_o0o_0oOo0> <<EMPTY_NAME>>;

		// Token: 0x040006F7 RID: 1783
		internal string <<EMPTY_NAME>>;

		// Token: 0x0200017D RID: 381
		internal class o_o0o_0oOo0
		{
			// Token: 0x06001233 RID: 4659 RVA: 0x00080C03 File Offset: 0x0007EE03
			internal o_o0o_0oOo0(ToolStripItem A_0, ToolStripItemCollection A_1)
			{
				this.O0._Oo__OOO. = A_0;
				this.O0._Oo__OOO. = A_1;
			}

			// Token: 0x040006F8 RID: 1784
			internal ToolStripItemCollection <<EMPTY_NAME>>;

			// Token: 0x040006F9 RID: 1785
			internal ToolStripItem <<EMPTY_NAME>>;
		}
	}
}
