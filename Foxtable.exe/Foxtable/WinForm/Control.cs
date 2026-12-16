using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using C1.Win.C1Command;
using C1.Win.C1Gauge;
using C1.Win.C1Input;
using C1.Win.C1Themes;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.WinForm
{
	// Token: 0x0200026E RID: 622
	[ComVisible(true)]
	public class Control
	{
		// Token: 0x06001DF7 RID: 7671 RVA: 0x000CF8A4 File Offset: 0x000CDAA4
		public Control(Control A_0, ControlTypeEnum A_1)
		{
			this.O0.__O_ooo. = A_0;
			this.O0.__O_ooo. = A_1;
			this.O0.__O_ooo. = A_0.PointToClient(Control.MousePosition);
		}

		/// <summary>
		/// 返回或设置控件的绑定字段
		/// </summary>
		// Token: 0x17000659 RID: 1625
		// (get) Token: 0x06001DF8 RID: 7672 RVA: 0x000CF8CC File Offset: 0x000CDACC
		// (set) Token: 0x06001DF9 RID: 7673 RVA: 0x000CF966 File Offset: 0x000CDB66
		[o_00__("1860")]
		public virtual string BindingField
		{
			get
			{
				if (this.O0.__O_ooo..DataBindings.Count > 0)
				{
					Binding binding = this.O0.__O_ooo..DataBindings[0];
					if (binding.DataSource is OOOoO__0_o0)
					{
						return ((OOOoO__0_o0)binding.DataSource).oo0O.oo_O0__O.() + "." + binding.BindingMemberInfo.BindingField;
					}
					if (binding.DataSource == OO_00oOO.Vars.VariableTable)
					{
						return "全局变量." + binding.BindingMemberInfo.BindingField;
					}
				}
				return null;
			}
			set
			{
			}
		}

		/// <summary>
		/// 是否只读，仅对可编辑控件有效
		/// </summary>
		// Token: 0x1700065A RID: 1626
		// (get) Token: 0x06001DFA RID: 7674 RVA: 0x000CF968 File Offset: 0x000CDB68
		// (set) Token: 0x06001DFB RID: 7675 RVA: 0x000CF96B File Offset: 0x000CDB6B
		[o_00__("0749")]
		public virtual BooleanEnum ReadOnly
		{
			get
			{
				return BooleanEnum.Default;
			}
			set
			{
			}
		}

		// Token: 0x06001DFC RID: 7676 RVA: 0x000CF96D File Offset: 0x000CDB6D
		public void RefrshReadonly()
		{
			if (this.O0.__O_ooo. is O_OoO)
			{
				((O_OoO)this.O0.__O_ooo.).SetReadOnlyProperty();
			}
		}

		/// <summary>
		/// 返回底层控件
		/// </summary>
		// Token: 0x1700065B RID: 1627
		// (get) Token: 0x06001DFD RID: 7677 RVA: 0x000CF98C File Offset: 0x000CDB8C
		public Control BaseControl
		{
			get
			{
				return this.O0.__O_ooo.;
			}
		}

		/// <summary>
		/// 控件名
		/// </summary>
		// Token: 0x1700065C RID: 1628
		// (get) Token: 0x06001DFE RID: 7678 RVA: 0x000CF994 File Offset: 0x000CDB94
		// (set) Token: 0x06001DFF RID: 7679 RVA: 0x000CF9A1 File Offset: 0x000CDBA1
		public virtual string Name
		{
			get
			{
				return this.O0.__O_ooo..Name;
			}
			set
			{
				this.O0.__O_ooo..Name = value;
			}
		}

		/// <summary>
		/// 控件是否可用
		/// </summary>
		// Token: 0x1700065D RID: 1629
		// (get) Token: 0x06001E00 RID: 7680 RVA: 0x000CF9AF File Offset: 0x000CDBAF
		// (set) Token: 0x06001E01 RID: 7681 RVA: 0x000CF9BC File Offset: 0x000CDBBC
		[o_00__("0714")]
		public bool Enabled
		{
			get
			{
				return this.O0.__O_ooo..Enabled;
			}
			set
			{
				if (this.Form == null || this.Form.oOOo0OOO_o_.O0. != this.O0.__O_ooo.)
				{
					this.O0.__O_ooo..Enabled = value;
				}
			}
		}

		/// <summary>
		/// 控件是否可见
		/// </summary>
		// Token: 0x1700065E RID: 1630
		// (get) Token: 0x06001E02 RID: 7682 RVA: 0x000CF9E5 File Offset: 0x000CDBE5
		// (set) Token: 0x06001E03 RID: 7683 RVA: 0x000CF9F2 File Offset: 0x000CDBF2
		[o_00__("0715")]
		public bool Visible
		{
			get
			{
				return this.O0.__O_ooo..Visible;
			}
			set
			{
				this.O0.__O_ooo..Visible = value;
			}
		}

		/// <summary>
		/// 控件水平位置，单位为像素。
		/// </summary>
		// Token: 0x1700065F RID: 1631
		// (get) Token: 0x06001E04 RID: 7684 RVA: 0x000CFA00 File Offset: 0x000CDC00
		// (set) Token: 0x06001E05 RID: 7685 RVA: 0x000CFA0D File Offset: 0x000CDC0D
		public int Left
		{
			get
			{
				return this.O0.__O_ooo..Left;
			}
			set
			{
				this.O0.__O_ooo..Left = value;
			}
		}

		/// <summary>
		/// 控件垂直位置，单位为像素。
		/// </summary>
		// Token: 0x17000660 RID: 1632
		// (get) Token: 0x06001E06 RID: 7686 RVA: 0x000CFA1B File Offset: 0x000CDC1B
		// (set) Token: 0x06001E07 RID: 7687 RVA: 0x000CFA28 File Offset: 0x000CDC28
		public int Top
		{
			get
			{
				return this.O0.__O_ooo..Top;
			}
			set
			{
				this.O0.__O_ooo..Top = value;
			}
		}

		/// <summary>
		/// 控件宽度，单位为像素
		/// </summary>
		// Token: 0x17000661 RID: 1633
		// (get) Token: 0x06001E08 RID: 7688 RVA: 0x000CFA36 File Offset: 0x000CDC36
		// (set) Token: 0x06001E09 RID: 7689 RVA: 0x000CFA43 File Offset: 0x000CDC43
		public virtual int Width
		{
			get
			{
				return this.O0.__O_ooo..Width;
			}
			set
			{
				this.O0.__O_ooo..Width = value;
			}
		}

		/// <summary>
		/// 控件高度，单位为像素
		/// </summary>
		// Token: 0x17000662 RID: 1634
		// (get) Token: 0x06001E0A RID: 7690 RVA: 0x000CFA51 File Offset: 0x000CDC51
		// (set) Token: 0x06001E0B RID: 7691 RVA: 0x000CFA5E File Offset: 0x000CDC5E
		public virtual int Height
		{
			get
			{
				return this.O0.__O_ooo..Height;
			}
			set
			{
				this.O0.__O_ooo..Height = value;
			}
		}

		/// <summary>
		/// 锚定位置
		/// </summary>
		// Token: 0x17000663 RID: 1635
		// (get) Token: 0x06001E0C RID: 7692 RVA: 0x000CFA6C File Offset: 0x000CDC6C
		// (set) Token: 0x06001E0D RID: 7693 RVA: 0x000CFA79 File Offset: 0x000CDC79
		[o_00__("0701")]
		public AnchorStyles Anchor
		{
			get
			{
				return this.O0.__O_ooo..Anchor;
			}
			set
			{
				this.O0.__O_ooo..Anchor = value;
			}
		}

		/// <summary>
		/// 停靠位置
		/// </summary>
		// Token: 0x17000664 RID: 1636
		// (get) Token: 0x06001E0E RID: 7694 RVA: 0x000CFA87 File Offset: 0x000CDC87
		// (set) Token: 0x06001E0F RID: 7695 RVA: 0x000CFA94 File Offset: 0x000CDC94
		[o_00__("0702")]
		public DockStyle Dock
		{
			get
			{
				return this.O0.__O_ooo..Dock;
			}
			set
			{
				this.O0.__O_ooo..Dock = value;
			}
		}

		/// <summary>
		/// 背景颜色
		/// </summary>
		// Token: 0x17000665 RID: 1637
		// (get) Token: 0x06001E10 RID: 7696 RVA: 0x000CFAA4 File Offset: 0x000CDCA4
		// (set) Token: 0x06001E11 RID: 7697 RVA: 0x000CFAE0 File Offset: 0x000CDCE0
		[o_00__("0720")]
		public virtual Color BackColor
		{
			get
			{
				Color result;
				if (this.O0.__O_ooo. is WebViewer)
				{
					result = ((WebViewer)this.O0.__O_ooo.).DefaultBackgroundColor;
				}
				else
				{
					result = this.O0.__O_ooo..BackColor;
				}
				return result;
			}
			set
			{
				if (this.O0.__O_ooo. is C1TextBox)
				{
					((C1TextBox)this.O0.__O_ooo.).BackColor = value;
					return;
				}
				if (this.O0.__O_ooo. is WebViewer)
				{
					((WebViewer)this.O0.__O_ooo.).DefaultBackgroundColor = value;
					return;
				}
				this.O0.__O_ooo..BackColor = value;
			}
		}

		/// <summary>
		/// 字体颜色
		/// </summary>
		// Token: 0x17000666 RID: 1638
		// (get) Token: 0x06001E12 RID: 7698 RVA: 0x000CFB37 File Offset: 0x000CDD37
		// (set) Token: 0x06001E13 RID: 7699 RVA: 0x000CFB44 File Offset: 0x000CDD44
		[o_00__("0721")]
		public virtual Color ForeColor
		{
			get
			{
				return this.O0.__O_ooo..ForeColor;
			}
			set
			{
				this.O0.__O_ooo..ForeColor = value;
			}
		}

		/// <summary>
		/// 字体
		/// </summary>
		// Token: 0x17000667 RID: 1639
		// (get) Token: 0x06001E14 RID: 7700 RVA: 0x000CFB52 File Offset: 0x000CDD52
		// (set) Token: 0x06001E15 RID: 7701 RVA: 0x000CFB60 File Offset: 0x000CDD60
		[o_00__("0722")]
		public Font Font
		{
			get
			{
				return this.O0.__O_ooo..Font;
			}
			set
			{
				this.O0.__O_ooo..Font = (Font)value.Clone();
				if (this.O0.__O_ooo. is C1TopicBar)
				{
					C1TopicBar c1TopicBar = (C1TopicBar)this.O0.__O_ooo.;
					c1TopicBar.PageStyle.NormalPage.NormalCaption.Font = value;
					c1TopicBar.PageStyle.NormalPage.MouseOverCaption.Font = value;
					c1TopicBar.PageStyle.NormalPage.PressedCaption.Font = value;
				}
			}
		}

		/// <summary>
		/// Tab健顺序
		/// </summary>
		// Token: 0x17000668 RID: 1640
		// (get) Token: 0x06001E16 RID: 7702 RVA: 0x000CFBDE File Offset: 0x000CDDDE
		// (set) Token: 0x06001E17 RID: 7703 RVA: 0x000CFBEB File Offset: 0x000CDDEB
		public int TabIndex
		{
			get
			{
				return this.O0.__O_ooo..TabIndex;
			}
			set
			{
				this.O0.__O_ooo..TabIndex = value;
			}
		}

		/// <summary>
		/// 是否允许通过按Tab健将焦点移到这个控件
		/// </summary>
		// Token: 0x17000669 RID: 1641
		// (get) Token: 0x06001E18 RID: 7704 RVA: 0x000CFBF9 File Offset: 0x000CDDF9
		// (set) Token: 0x06001E19 RID: 7705 RVA: 0x000CFC09 File Offset: 0x000CDE09
		public bool TabStop
		{
			get
			{
				return !this.O0.__O_ooo..TabStop;
			}
			set
			{
				this.O0.__O_ooo..TabStop = !value;
			}
		}

		/// <summary>
		/// 是否触发Validateing事件
		/// </summary>
		// Token: 0x1700066A RID: 1642
		// (get) Token: 0x06001E1A RID: 7706 RVA: 0x000CFC1A File Offset: 0x000CDE1A
		// (set) Token: 0x06001E1B RID: 7707 RVA: 0x000CFC27 File Offset: 0x000CDE27
		[o_00__("2480")]
		public bool CausesValidation
		{
			get
			{
				return this.O0.__O_ooo..CausesValidation;
			}
			set
			{
				this.O0.__O_ooo..CausesValidation = value;
			}
		}

		/// <summary>
		/// 是否处于最顶端
		/// </summary>
		// Token: 0x1700066B RID: 1643
		// (get) Token: 0x06001E1C RID: 7708 RVA: 0x000CFC35 File Offset: 0x000CDE35
		// (set) Token: 0x06001E1D RID: 7709 RVA: 0x000CFC38 File Offset: 0x000CDE38
		[o_00__("0723")]
		public bool TopMost
		{
			get
			{
				return false;
			}
			set
			{
				if (value)
				{
					this.BackMost = false;
					this.O0.__O_ooo..BringToFront();
				}
			}
		}

		/// <summary>
		/// 是否处于最底端
		/// </summary>
		// Token: 0x1700066C RID: 1644
		// (get) Token: 0x06001E1E RID: 7710 RVA: 0x000CFC4F File Offset: 0x000CDE4F
		// (set) Token: 0x06001E1F RID: 7711 RVA: 0x000CFC52 File Offset: 0x000CDE52
		[o_00__("0724")]
		public bool BackMost
		{
			get
			{
				return false;
			}
			set
			{
				if (value)
				{
					this.TopMost = false;
					this.O0.__O_ooo..SendToBack();
				}
			}
		}

		/// <summary>
		/// 是否可打印
		/// </summary>
		// Token: 0x1700066D RID: 1645
		// (get) Token: 0x06001E20 RID: 7712 RVA: 0x000CFC6C File Offset: 0x000CDE6C
		// (set) Token: 0x06001E21 RID: 7713 RVA: 0x000CFCA9 File Offset: 0x000CDEA9
		[o_00__("1604")]
		public bool Printable
		{
			get
			{
				bool printable;
				if (this.O0_.__0o..PrintSettings.CanExtend(this.O0.__O_ooo.))
				{
					printable = this.O0_.__0o..PrintSettings.GetPrintable(this.O0.__O_ooo.);
				}
				return printable;
			}
			set
			{
				if (this.O0_.__0o..PrintSettings.CanExtend(this.O0.__O_ooo.))
				{
					this.O0_.__0o..PrintSettings.SetPrintable(this.O0.__O_ooo., value);
				}
			}
		}

		/// <summary>
		/// 在打印此控件之前，是否另起一页
		/// </summary>
		// Token: 0x1700066E RID: 1646
		// (get) Token: 0x06001E22 RID: 7714 RVA: 0x000CFCDC File Offset: 0x000CDEDC
		// (set) Token: 0x06001E23 RID: 7715 RVA: 0x000CFD19 File Offset: 0x000CDF19
		[o_00__("1604")]
		public bool NewPage
		{
			get
			{
				bool newPage;
				if (this.O0_.__0o..PrintSettings.CanExtend(this.O0.__O_ooo.))
				{
					newPage = this.O0_.__0o..PrintSettings.GetNewPage(this.O0.__O_ooo.);
				}
				return newPage;
			}
			set
			{
				if (this.O0_.__0o..PrintSettings.CanExtend(this.O0.__O_ooo.))
				{
					this.O0_.__0o..PrintSettings.SetNewPage(this.O0.__O_ooo., value);
				}
			}
		}

		/// <summary>
		/// 是否打印边框
		/// </summary>
		// Token: 0x1700066F RID: 1647
		// (get) Token: 0x06001E24 RID: 7716 RVA: 0x000CFD4C File Offset: 0x000CDF4C
		// (set) Token: 0x06001E25 RID: 7717 RVA: 0x000CFD89 File Offset: 0x000CDF89
		[o_00__("3102")]
		public bool PrintBorder
		{
			get
			{
				bool result;
				if (this.O0_.__0o..PrintSettings.CanExtend(this.O0.__O_ooo.))
				{
					result = this.O0_.__0o..PrintSettings.O_o0_o.O_.(this.O0.__O_ooo.);
				}
				return result;
			}
			set
			{
				if (this.O0_.__0o..PrintSettings.CanExtend(this.O0.__O_ooo.))
				{
					this.O0_.__0o..PrintSettings.O_o0_o.O_.(this.O0.__O_ooo., value);
				}
			}
		}

		/// <summary>
		/// 刷新
		/// </summary>
		// Token: 0x06001E26 RID: 7718 RVA: 0x000CFDBA File Offset: 0x000CDFBA
		public void Refresh()
		{
			this.O0.__O_ooo..Refresh();
		}

		/// <summary>
		/// 控件位置
		/// </summary>
		// Token: 0x17000670 RID: 1648
		// (get) Token: 0x06001E27 RID: 7719 RVA: 0x000CFDC7 File Offset: 0x000CDFC7
		// (set) Token: 0x06001E28 RID: 7720 RVA: 0x000CFDD4 File Offset: 0x000CDFD4
		public Point Location
		{
			get
			{
				return this.O0.__O_ooo..Location;
			}
			set
			{
				this.O0.__O_ooo..Location = value;
			}
		}

		/// <summary>
		/// 控件大小
		/// </summary>
		// Token: 0x17000671 RID: 1649
		// (get) Token: 0x06001E29 RID: 7721 RVA: 0x000CFDE2 File Offset: 0x000CDFE2
		// (set) Token: 0x06001E2A RID: 7722 RVA: 0x000CFDEF File Offset: 0x000CDFEF
		public Size Size
		{
			get
			{
				return this.O0.__O_ooo..Size;
			}
			set
			{
				this.O0.__O_ooo..Size = value;
			}
		}

		/// <summary>
		/// 控件是否获得了焦点
		/// </summary>
		// Token: 0x17000672 RID: 1650
		// (get) Token: 0x06001E2B RID: 7723 RVA: 0x000CFDFD File Offset: 0x000CDFFD
		public bool Focused
		{
			get
			{
				return this.O0.__O_ooo..Focused;
			}
		}

		/// <summary>
		/// 光标形状
		/// </summary>
		// Token: 0x17000673 RID: 1651
		// (get) Token: 0x06001E2C RID: 7724 RVA: 0x000CFE0A File Offset: 0x000CE00A
		// (set) Token: 0x06001E2D RID: 7725 RVA: 0x000CFE17 File Offset: 0x000CE017
		public Cursor Cursor
		{
			get
			{
				return this.O0.__O_ooo..Cursor;
			}
			set
			{
				if (!(this.O0.__O_ooo. is WebBrowser))
				{
					this.O0.__O_ooo..Cursor = value;
				}
			}
		}

		// Token: 0x17000674 RID: 1652
		// (get) Token: 0x06001E2E RID: 7726 RVA: 0x000CFE32 File Offset: 0x000CE032
		// (set) Token: 0x06001E2F RID: 7727 RVA: 0x000CFE3F File Offset: 0x000CE03F
		[EditorBrowsable(EditorBrowsableState.Never)]
		public CursorEnum CursorType
		{
			get
			{
				return O0_0_O__.oo0O.OooOO0.(this.Cursor);
			}
			set
			{
				this.Cursor = O0_0_O__.oo0O.OooOO0.(value);
			}
		}

		/// <summary>
		/// 动态提示内容
		/// </summary>
		// Token: 0x17000675 RID: 1653
		// (get) Token: 0x06001E30 RID: 7728 RVA: 0x000CFE50 File Offset: 0x000CE050
		// (set) Token: 0x06001E31 RID: 7729 RVA: 0x000CFE90 File Offset: 0x000CE090
		[o_00__("1282")]
		public string ToolTip
		{
			get
			{
				string result;
				if (this.O0.__O_ooo..FindForm() != null)
				{
					result = this.Form.Pane.ToolTip1.GetToolTip(this.O0.__O_ooo.);
				}
				else
				{
					result = this.O0.__O_ooo.;
				}
				return result;
			}
			set
			{
				this.O0.__O_ooo. = value;
				if (this.O0.__O_ooo..FindForm() != null)
				{
					this.Form.Pane.ToolTip1.SetToolTip(this.O0.__O_ooo., value);
				}
			}
		}

		/// <summary>
		/// 错误提示内容
		/// </summary>
		// Token: 0x17000676 RID: 1654
		// (get) Token: 0x06001E32 RID: 7730 RVA: 0x000CFEC4 File Offset: 0x000CE0C4
		// (set) Token: 0x06001E33 RID: 7731 RVA: 0x000CFF04 File Offset: 0x000CE104
		[o_00__("2676")]
		public string Error
		{
			get
			{
				string result;
				if (this.O0.__O_ooo..FindForm() != null)
				{
					result = this.Form.Pane.ErrorProvider1.GetError(this.O0.__O_ooo.);
				}
				else
				{
					result = this.O0.__O_ooo.;
				}
				return result;
			}
			set
			{
				this.O0.__O_ooo. = value;
				if (this.O0.__O_ooo..FindForm() != null)
				{
					this.Form.Pane.ErrorProvider1.SetError(this.O0.__O_ooo., value);
				}
			}
		}

		/// <summary>
		/// 在此控件位置显示一个提示信息，直到执行HideToolTip方法，否则这个提示信息会一直显示
		/// </summary>
		/// <param name="info">要提示的信息</param>
		/// <param name="duration">设置显示持续的时间，单位为毫秒，如果省略，则一直显示，直到执行HideToolTip方法</param>
		// Token: 0x06001E34 RID: 7732 RVA: 0x000CFF38 File Offset: 0x000CE138
		[o_00__("2686")]
		public void ShowToolTip(string info, int duration = -1)
		{
			if (duration <= 0)
			{
				this.Form.Pane.ToolTip1.Show(info, this.BaseControl, this.BaseControl.ClientSize.Width, this.BaseControl.ClientSize.Height);
				return;
			}
			this.Form.Pane.ToolTip1.Show(info, this.BaseControl, duration);
		}

		// Token: 0x06001E35 RID: 7733 RVA: 0x000CFFAC File Offset: 0x000CE1AC
		public void ShowToolTip(string info, int X, int Y, int duration = -1)
		{
			if (duration <= 0)
			{
				this.Form.Pane.ToolTip1.Show(info, this.BaseControl, X, Y);
				return;
			}
			this.Form.Pane.ToolTip1.Show(info, this.BaseControl, X, Y, duration);
		}

		// Token: 0x06001E36 RID: 7734 RVA: 0x000CFFFD File Offset: 0x000CE1FD
		public void ShowToolTip(string info, Point location, int duration = -1)
		{
			this.ShowToolTip(info, location.X, location.Y, duration);
		}

		/// <summary>
		/// 隐藏此控件的提示信息
		/// </summary>
		// Token: 0x06001E37 RID: 7735 RVA: 0x000D0015 File Offset: 0x000CE215
		[o_00__("2688")]
		public void HideToolTip()
		{
			this.Form.Pane.ToolTip1.Hide(this.BaseControl);
		}

		// Token: 0x17000677 RID: 1655
		// (get) Token: 0x06001E38 RID: 7736 RVA: 0x000D0032 File Offset: 0x000CE232
		internal string ToolTipText
		{
			get
			{
				return this.O0.__O_ooo.;
			}
		}

		/// <summary>
		/// 将焦点移到此控件
		/// </summary>
		// Token: 0x06001E39 RID: 7737 RVA: 0x000D003C File Offset: 0x000CE23C
		[o_00__("0729")]
		public void Select()
		{
			int num;
			int num4;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				this.O0.__O_ooo..Select();
				IL_14:
				num2 = 3;
				if (!this.O0.__O_ooo..CanFocus)
				{
					goto IL_31;
				}
				IL_23:
				num2 = 4;
				this.O0.__O_ooo..Focus();
				IL_31:
				goto IL_94;
				IL_33:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_55:
				goto IL_89;
				IL_57:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_67:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_57;
			}
			IL_89:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_94:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		/// <summary>
		/// 将控件中的内容写入到绑定字段或者变量中
		/// </summary>
		// Token: 0x06001E3A RID: 7738 RVA: 0x000D00F8 File Offset: 0x000CE2F8
		[o_00__("0731")]
		public void WriteValue()
		{
			if (this.O0.__O_ooo..DataBindings.Count > 0 && this.O0.__O_ooo..DataBindings[0].BindingManagerBase.Count > 0)
			{
				DataRowView dataRowView = (DataRowView)this.O0.__O_ooo..DataBindings[0].BindingManagerBase.Current;
				if (this.O0.__O_ooo. is C1TextBox)
				{
					string text = dataRowView[this.O0.__O_ooo..DataBindings[0].BindingMemberInfo.BindingField].ToString();
					C1TextBox c1TextBox = (C1TextBox)this.O0.__O_ooo.;
					if (!c1TextBox.UpdateValueWithCurrentText())
					{
						return;
					}
					if (c1TextBox.Value == null)
					{
						if (Operators.CompareString(text, "", true) == 0)
						{
							return;
						}
					}
					else if (Operators.CompareString(c1TextBox.Value.ToString(), text, true) == 0)
					{
						return;
					}
				}
				this.O0.__O_ooo..DataBindings[0].WriteValue();
				dataRowView.EndEdit();
			}
		}

		/// <summary>
		/// 从绑定字段或者变量中读取数据到控件中
		/// </summary>
		// Token: 0x06001E3B RID: 7739 RVA: 0x000D01F1 File Offset: 0x000CE3F1
		[o_00__("0730")]
		public void ReadValue()
		{
			if (this.O0.__O_ooo..DataBindings.Count > 0)
			{
				this.O0.__O_ooo..DataBindings[0].ReadValue();
			}
		}

		/// <summary>
		/// 获取绑定的Table
		/// </summary>
		// Token: 0x17000678 RID: 1656
		// (get) Token: 0x06001E3C RID: 7740 RVA: 0x000D021C File Offset: 0x000CE41C
		[o_00__("1523")]
		public Table BindTable
		{
			get
			{
				if (this.O0.__O_ooo..DataBindings.Count > 0)
				{
					Binding binding = this.O0.__O_ooo..DataBindings[0];
					if (!(this.O0.__O_ooo..DataBindings[0].DataSource is OOOoO__0_o0))
					{
						return null;
					}
					string text = ((OOOoO__0_o0)this.O0.__O_ooo..DataBindings[0].DataSource).oo0O.oo_O0__O.();
					if (OO_00oOO.Tables.get_Contains(text))
					{
						return OO_00oOO.Tables[text];
					}
				}
				return null;
			}
		}

		/// <summary>
		/// 如果已经绑定到Table，可以通过此属性获取当前Row
		/// </summary>
		// Token: 0x17000679 RID: 1657
		// (get) Token: 0x06001E3D RID: 7741 RVA: 0x000D02B0 File Offset: 0x000CE4B0
		public Row BindRow
		{
			get
			{
				if (this.O0.__O_ooo..DataBindings.Count > 0)
				{
					if (!(this.O0.__O_ooo..DataBindings[0].DataSource is OOOoO__0_o0))
					{
						return null;
					}
					string text = ((OOOoO__0_o0)this.O0.__O_ooo..DataBindings[0].DataSource).oo0O.oo_O0__O.();
					if (OO_00oOO.Tables.get_Contains(text))
					{
						return OO_00oOO.Tables[text].Current;
					}
				}
				return null;
			}
		}

		/// <summary>
		/// 如果已经绑定到Table，可以通过此属性获取绑定的Col
		/// </summary>
		// Token: 0x1700067A RID: 1658
		// (get) Token: 0x06001E3E RID: 7742 RVA: 0x000D0338 File Offset: 0x000CE538
		public Col BindCol
		{
			get
			{
				if (this.O0.__O_ooo..DataBindings.Count > 0)
				{
					BindingMemberInfo bindingMemberInfo = this.O0.__O_ooo..DataBindings[0].BindingMemberInfo;
					if (!(this.O0.__O_ooo..DataBindings[0].DataSource is OOOoO__0_o0))
					{
						return null;
					}
					string text = ((OOOoO__0_o0)this.O0.__O_ooo..DataBindings[0].DataSource).oo0O.oo_O0__O.();
					if (OO_00oOO.Tables.get_Contains(text) && OO_00oOO.Tables[text].Cols.Contains(bindingMemberInfo.BindingField))
					{
						return OO_00oOO.Tables[text].Cols[bindingMemberInfo.BindingField];
					}
					bindingMemberInfo = default(BindingMemberInfo);
				}
				return null;
			}
		}

		/// <summary>
		/// 设置控件位置和大小
		/// </summary>
		/// <param name="x">水平位置</param>
		/// <param name="y">垂直位置</param>
		/// <param name="Width">宽度</param>
		/// <param name="Height">高度</param>
		// Token: 0x06001E3F RID: 7743 RVA: 0x000D0409 File Offset: 0x000CE609
		[o_00__("0823")]
		public void SetBounds(int x, int y, int Width, int Height)
		{
			this.O0.__O_ooo..SetBounds(x, y, Width, Height);
		}

		/// <summary>
		/// 设置控件的中文输入法状态
		/// </summary>
		// Token: 0x1700067B RID: 1659
		// (get) Token: 0x06001E40 RID: 7744 RVA: 0x000D041C File Offset: 0x000CE61C
		// (set) Token: 0x06001E41 RID: 7745 RVA: 0x000D044C File Offset: 0x000CE64C
		[o_00__("1863")]
		public BooleanEnum ImeMode
		{
			get
			{
				ImeMode imeMode = this.O0.__O_ooo..ImeMode;
				BooleanEnum result;
				if (imeMode != System.Windows.Forms.ImeMode.On)
				{
					if (imeMode != System.Windows.Forms.ImeMode.Close)
					{
						result = BooleanEnum.Default;
					}
					else
					{
						result = BooleanEnum.False;
					}
				}
				else
				{
					result = BooleanEnum.True;
				}
				return result;
			}
			set
			{
				switch (value)
				{
				case BooleanEnum.Default:
					this.O0.__O_ooo..ImeMode = System.Windows.Forms.ImeMode.NoControl;
					return;
				case BooleanEnum.True:
					this.O0.__O_ooo..ImeMode = System.Windows.Forms.ImeMode.On;
					return;
				case BooleanEnum.False:
					this.O0.__O_ooo..ImeMode = System.Windows.Forms.ImeMode.Close;
					return;
				default:
					return;
				}
			}
		}

		/// <summary>
		/// 控件所在的窗口
		/// </summary>
		// Token: 0x1700067C RID: 1660
		// (get) Token: 0x06001E42 RID: 7746 RVA: 0x000D0498 File Offset: 0x000CE698
		public Form Form
		{
			get
			{
				Form result;
				if (this.O0_.__0o. != null)
				{
					result = this.O0_.__0o.;
				}
				else
				{
					Control control = this.O0.__O_ooo.;
					for (;;)
					{
						control = control.Parent;
						if (control is FormPanel)
						{
							break;
						}
						if (control == null)
						{
							goto Block_4;
						}
					}
					if (OO_00oOO.Forms.Contains(control.Name))
					{
						return OO_00oOO.Forms[control.Name];
					}
					return null;
					Block_4:
					result = null;
				}
				return result;
			}
		}

		/// <summary>
		/// 获取父控件
		/// </summary>
		// Token: 0x1700067D RID: 1661
		// (get) Token: 0x06001E43 RID: 7747 RVA: 0x000D04FC File Offset: 0x000CE6FC
		public object Parent
		{
			get
			{
				object result;
				if (this.O0.__O_ooo..Parent is TabPage || this.O0.__O_ooo..Parent is NavPage)
				{
					result = this.O0.__O_ooo..Parent;
				}
				else if (this.O0.__O_ooo..Parent is SplitterPanel)
				{
					result = new SplitPanel((SplitterPanel)this.O0.__O_ooo..Parent);
				}
				else if (this.O0.__O_ooo..Parent is FormPanel)
				{
					result = this.Form;
				}
				else if (this.O0.__O_ooo..Parent.Parent != null && this.O0.__O_ooo..Parent.Parent is CustomPictureBox)
				{
					result = new PictureBox((CustomPictureBox)this.O0.__O_ooo..Parent.Parent);
				}
				else if (this.O0.__O_ooo..Parent is GroupBox || this.O0.__O_ooo..Parent is Panel || this.O0.__O_ooo..Parent is C1Gauge)
				{
					result = oooO0.O_0.Oo_00.(this.O0.__O_ooo..Parent);
				}
				else
				{
					result = null;
				}
				return result;
			}
		}

		/// <summary>
		/// 设置控件的快捷菜单
		/// </summary>
		// Token: 0x1700067E RID: 1662
		// (get) Token: 0x06001E44 RID: 7748 RVA: 0x000D061C File Offset: 0x000CE81C
		// (set) Token: 0x06001E45 RID: 7749 RVA: 0x000D0652 File Offset: 0x000CE852
		[o_00__("3116")]
		public Strip ContextStrip
		{
			get
			{
				Strip result;
				if (this.O0.__O_ooo..ContextMenuStrip != null)
				{
					result = new Strip(this.O0.__O_ooo..ContextMenuStrip, this.O0_.__0o.);
				}
				else
				{
					result = null;
				}
				return result;
			}
			set
			{
				if (value == null)
				{
					this.O0.__O_ooo..ContextMenuStrip = null;
					return;
				}
				if (value.BaseControl is ContextMenuStrip)
				{
					this.O0.__O_ooo..ContextMenuStrip = (ContextMenuStrip)value.BaseControl;
				}
			}
		}

		/// <summary>
		/// 在该控件的指定位置显示指定的快捷菜单
		/// </summary>
		/// <param name="x">水平位置</param>
		/// <param name="y">垂直位置</param>
		/// <param name="Strip">要显示的快捷菜单</param>
		// Token: 0x06001E46 RID: 7750 RVA: 0x000D0687 File Offset: 0x000CE887
		[o_00__("3116")]
		public void ShowContextStrip(int x, int y, Strip Strip)
		{
			if (Strip.BaseControl is ContextMenuStrip)
			{
				((ContextMenuStrip)Strip.BaseControl).Show(this.BaseControl, x, y);
			}
		}

		// Token: 0x1700067F RID: 1663
		// (get) Token: 0x06001E47 RID: 7751 RVA: 0x000D06B0 File Offset: 0x000CE8B0
		public Point MousePosition
		{
			get
			{
				return this.O0.__O_ooo.;
			}
		}

		/// <summary>
		/// 设置控件样式
		/// </summary>
		// Token: 0x17000680 RID: 1664
		// (get) Token: 0x06001E48 RID: 7752 RVA: 0x000D06B8 File Offset: 0x000CE8B8
		// (set) Token: 0x06001E49 RID: 7753 RVA: 0x000D06E8 File Offset: 0x000CE8E8
		[o_00__("3305")]
		public string Theme
		{
			get
			{
				string result;
				if (C1ThemeController.IsObjectThemeable(this.BaseControl))
				{
					result = Main.O0.oOO00..o0_O._oO00_0O.(this.BaseControl);
				}
				else
				{
					result = null;
				}
				return result;
			}
			set
			{
				if (C1ThemeController.IsObjectThemeable(this.BaseControl))
				{
					if (this.BaseControl is SplitContainer)
					{
						SplitContainer splitContainer = (SplitContainer)this.BaseControl;
						bool flag = splitContainer.BackColor == splitContainer.Panel1.BackColor;
						bool flag2 = splitContainer.BackColor == splitContainer.Panel2.BackColor;
						Main.O0.oOO00..O_00_ooO_o_.O.(value, new object[]
						{
							this.BaseControl
						});
						if (flag)
						{
							splitContainer.Panel1.BackColor = splitContainer.BackColor;
						}
						if (flag2)
						{
							splitContainer.Panel2.BackColor = splitContainer.BackColor;
							return;
						}
					}
					else
					{
						Main.O0.oOO00..O_00_ooO_o_.O.(value, new object[]
						{
							this.BaseControl
						});
						if (this.BaseControl is C1DockingTab)
						{
							((C1DockingTab)this.BaseControl).TabSizeMode = TabSizeModeEnum.Normal;
						}
						if (this.BaseControl is C1Button)
						{
							C1Button c1Button = (C1Button)this.BaseControl;
							if (Operators.CompareString(value, "(none)", true) == 0)
							{
								if (c1Button.FlatStyle != FlatStyle.Flat)
								{
									c1Button.FlatStyle = FlatStyle.Flat;
									return;
								}
							}
							else if (c1Button.FlatStyle != FlatStyle.Standard)
							{
								c1Button.FlatStyle = FlatStyle.Standard;
							}
						}
					}
				}
			}
		}

		// Token: 0x04000CBE RID: 3262
		private Control <<EMPTY_NAME>>;

		// Token: 0x04000CBF RID: 3263
		internal ControlTypeEnum <<EMPTY_NAME>>;

		// Token: 0x04000CC0 RID: 3264
		private string <<EMPTY_NAME>>;

		// Token: 0x04000CC1 RID: 3265
		internal Form <<EMPTY_NAME>>;

		// Token: 0x04000CC2 RID: 3266
		private Point <<EMPTY_NAME>>;
	}
}
