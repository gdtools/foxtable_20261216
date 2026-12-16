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
	// Token: 0x02000261 RID: 609
	[ComVisible(true)]
	public class Control
	{
		// Token: 0x06001CA8 RID: 7336 RVA: 0x000B7494 File Offset: 0x000B5694
		public Control(Control A_0, ControlTypeEnum A_1)
		{
			this.O0.__O_ooo. = A_0;
			this.O0.__O_ooo. = A_1;
			this.O0.__O_ooo. = A_0.PointToClient(Control.MousePosition);
		}

		// Token: 0x17000658 RID: 1624
		// (get) Token: 0x06001CA9 RID: 7337 RVA: 0x000B74BC File Offset: 0x000B56BC
		// (set) Token: 0x06001CAA RID: 7338 RVA: 0x000B7556 File Offset: 0x000B5756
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

		// Token: 0x17000659 RID: 1625
		// (get) Token: 0x06001CAB RID: 7339 RVA: 0x000B7558 File Offset: 0x000B5758
		// (set) Token: 0x06001CAC RID: 7340 RVA: 0x000B755B File Offset: 0x000B575B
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

		// Token: 0x06001CAD RID: 7341 RVA: 0x000B755D File Offset: 0x000B575D
		public void RefrshReadonly()
		{
			if (this.O0.__O_ooo. is O_OoO)
			{
				((O_OoO)this.O0.__O_ooo.).SetReadOnlyProperty();
			}
		}

		// Token: 0x1700065A RID: 1626
		// (get) Token: 0x06001CAE RID: 7342 RVA: 0x000B757C File Offset: 0x000B577C
		public Control BaseControl
		{
			get
			{
				return this.O0.__O_ooo.;
			}
		}

		// Token: 0x1700065B RID: 1627
		// (get) Token: 0x06001CAF RID: 7343 RVA: 0x000B7584 File Offset: 0x000B5784
		// (set) Token: 0x06001CB0 RID: 7344 RVA: 0x000B7591 File Offset: 0x000B5791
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

		// Token: 0x1700065C RID: 1628
		// (get) Token: 0x06001CB1 RID: 7345 RVA: 0x000B759F File Offset: 0x000B579F
		// (set) Token: 0x06001CB2 RID: 7346 RVA: 0x000B75AC File Offset: 0x000B57AC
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

		// Token: 0x1700065D RID: 1629
		// (get) Token: 0x06001CB3 RID: 7347 RVA: 0x000B75D5 File Offset: 0x000B57D5
		// (set) Token: 0x06001CB4 RID: 7348 RVA: 0x000B75E2 File Offset: 0x000B57E2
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

		// Token: 0x1700065E RID: 1630
		// (get) Token: 0x06001CB5 RID: 7349 RVA: 0x000B75F0 File Offset: 0x000B57F0
		// (set) Token: 0x06001CB6 RID: 7350 RVA: 0x000B75FD File Offset: 0x000B57FD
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

		// Token: 0x1700065F RID: 1631
		// (get) Token: 0x06001CB7 RID: 7351 RVA: 0x000B760B File Offset: 0x000B580B
		// (set) Token: 0x06001CB8 RID: 7352 RVA: 0x000B7618 File Offset: 0x000B5818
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

		// Token: 0x17000660 RID: 1632
		// (get) Token: 0x06001CB9 RID: 7353 RVA: 0x000B7626 File Offset: 0x000B5826
		// (set) Token: 0x06001CBA RID: 7354 RVA: 0x000B7633 File Offset: 0x000B5833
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

		// Token: 0x17000661 RID: 1633
		// (get) Token: 0x06001CBB RID: 7355 RVA: 0x000B7641 File Offset: 0x000B5841
		// (set) Token: 0x06001CBC RID: 7356 RVA: 0x000B764E File Offset: 0x000B584E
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

		// Token: 0x17000662 RID: 1634
		// (get) Token: 0x06001CBD RID: 7357 RVA: 0x000B765C File Offset: 0x000B585C
		// (set) Token: 0x06001CBE RID: 7358 RVA: 0x000B7669 File Offset: 0x000B5869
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

		// Token: 0x17000663 RID: 1635
		// (get) Token: 0x06001CBF RID: 7359 RVA: 0x000B7677 File Offset: 0x000B5877
		// (set) Token: 0x06001CC0 RID: 7360 RVA: 0x000B7684 File Offset: 0x000B5884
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

		// Token: 0x17000664 RID: 1636
		// (get) Token: 0x06001CC1 RID: 7361 RVA: 0x000B7694 File Offset: 0x000B5894
		// (set) Token: 0x06001CC2 RID: 7362 RVA: 0x000B76D0 File Offset: 0x000B58D0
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

		// Token: 0x17000665 RID: 1637
		// (get) Token: 0x06001CC3 RID: 7363 RVA: 0x000B7727 File Offset: 0x000B5927
		// (set) Token: 0x06001CC4 RID: 7364 RVA: 0x000B7734 File Offset: 0x000B5934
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

		// Token: 0x17000666 RID: 1638
		// (get) Token: 0x06001CC5 RID: 7365 RVA: 0x000B7742 File Offset: 0x000B5942
		// (set) Token: 0x06001CC6 RID: 7366 RVA: 0x000B7750 File Offset: 0x000B5950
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

		// Token: 0x17000667 RID: 1639
		// (get) Token: 0x06001CC7 RID: 7367 RVA: 0x000B77CE File Offset: 0x000B59CE
		// (set) Token: 0x06001CC8 RID: 7368 RVA: 0x000B77DB File Offset: 0x000B59DB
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

		// Token: 0x17000668 RID: 1640
		// (get) Token: 0x06001CC9 RID: 7369 RVA: 0x000B77E9 File Offset: 0x000B59E9
		// (set) Token: 0x06001CCA RID: 7370 RVA: 0x000B77F9 File Offset: 0x000B59F9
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

		// Token: 0x17000669 RID: 1641
		// (get) Token: 0x06001CCB RID: 7371 RVA: 0x000B780A File Offset: 0x000B5A0A
		// (set) Token: 0x06001CCC RID: 7372 RVA: 0x000B7817 File Offset: 0x000B5A17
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

		// Token: 0x1700066A RID: 1642
		// (get) Token: 0x06001CCD RID: 7373 RVA: 0x000B7825 File Offset: 0x000B5A25
		// (set) Token: 0x06001CCE RID: 7374 RVA: 0x000B7828 File Offset: 0x000B5A28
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

		// Token: 0x1700066B RID: 1643
		// (get) Token: 0x06001CCF RID: 7375 RVA: 0x000B783F File Offset: 0x000B5A3F
		// (set) Token: 0x06001CD0 RID: 7376 RVA: 0x000B7842 File Offset: 0x000B5A42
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

		// Token: 0x1700066C RID: 1644
		// (get) Token: 0x06001CD1 RID: 7377 RVA: 0x000B785C File Offset: 0x000B5A5C
		// (set) Token: 0x06001CD2 RID: 7378 RVA: 0x000B7899 File Offset: 0x000B5A99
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

		// Token: 0x1700066D RID: 1645
		// (get) Token: 0x06001CD3 RID: 7379 RVA: 0x000B78CC File Offset: 0x000B5ACC
		// (set) Token: 0x06001CD4 RID: 7380 RVA: 0x000B7909 File Offset: 0x000B5B09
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

		// Token: 0x1700066E RID: 1646
		// (get) Token: 0x06001CD5 RID: 7381 RVA: 0x000B793C File Offset: 0x000B5B3C
		// (set) Token: 0x06001CD6 RID: 7382 RVA: 0x000B7979 File Offset: 0x000B5B79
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

		// Token: 0x06001CD7 RID: 7383 RVA: 0x000B79AA File Offset: 0x000B5BAA
		public void Refresh()
		{
			this.O0.__O_ooo..Refresh();
		}

		// Token: 0x1700066F RID: 1647
		// (get) Token: 0x06001CD8 RID: 7384 RVA: 0x000B79B7 File Offset: 0x000B5BB7
		// (set) Token: 0x06001CD9 RID: 7385 RVA: 0x000B79C4 File Offset: 0x000B5BC4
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

		// Token: 0x17000670 RID: 1648
		// (get) Token: 0x06001CDA RID: 7386 RVA: 0x000B79D2 File Offset: 0x000B5BD2
		// (set) Token: 0x06001CDB RID: 7387 RVA: 0x000B79DF File Offset: 0x000B5BDF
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

		// Token: 0x17000671 RID: 1649
		// (get) Token: 0x06001CDC RID: 7388 RVA: 0x000B79ED File Offset: 0x000B5BED
		public bool Focused
		{
			get
			{
				return this.O0.__O_ooo..Focused;
			}
		}

		// Token: 0x17000672 RID: 1650
		// (get) Token: 0x06001CDD RID: 7389 RVA: 0x000B79FA File Offset: 0x000B5BFA
		// (set) Token: 0x06001CDE RID: 7390 RVA: 0x000B7A07 File Offset: 0x000B5C07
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

		// Token: 0x17000673 RID: 1651
		// (get) Token: 0x06001CDF RID: 7391 RVA: 0x000B7A22 File Offset: 0x000B5C22
		// (set) Token: 0x06001CE0 RID: 7392 RVA: 0x000B7A2F File Offset: 0x000B5C2F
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

		// Token: 0x17000674 RID: 1652
		// (get) Token: 0x06001CE1 RID: 7393 RVA: 0x000B7A40 File Offset: 0x000B5C40
		// (set) Token: 0x06001CE2 RID: 7394 RVA: 0x000B7A80 File Offset: 0x000B5C80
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

		// Token: 0x17000675 RID: 1653
		// (get) Token: 0x06001CE3 RID: 7395 RVA: 0x000B7AB4 File Offset: 0x000B5CB4
		// (set) Token: 0x06001CE4 RID: 7396 RVA: 0x000B7AF4 File Offset: 0x000B5CF4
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

		// Token: 0x06001CE5 RID: 7397 RVA: 0x000B7B28 File Offset: 0x000B5D28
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

		// Token: 0x06001CE6 RID: 7398 RVA: 0x000B7B9C File Offset: 0x000B5D9C
		public void ShowToolTip(string info, int X, int Y, int duration = -1)
		{
			if (duration <= 0)
			{
				this.Form.Pane.ToolTip1.Show(info, this.BaseControl, X, Y);
				return;
			}
			this.Form.Pane.ToolTip1.Show(info, this.BaseControl, X, Y, duration);
		}

		// Token: 0x06001CE7 RID: 7399 RVA: 0x000B7BED File Offset: 0x000B5DED
		public void ShowToolTip(string info, Point location, int duration = -1)
		{
			this.ShowToolTip(info, location.X, location.Y, duration);
		}

		// Token: 0x06001CE8 RID: 7400 RVA: 0x000B7C05 File Offset: 0x000B5E05
		[o_00__("2688")]
		public void HideToolTip()
		{
			this.Form.Pane.ToolTip1.Hide(this.BaseControl);
		}

		// Token: 0x17000676 RID: 1654
		// (get) Token: 0x06001CE9 RID: 7401 RVA: 0x000B7C22 File Offset: 0x000B5E22
		internal string ToolTipText
		{
			get
			{
				return this.O0.__O_ooo.;
			}
		}

		// Token: 0x06001CEA RID: 7402 RVA: 0x000B7C2C File Offset: 0x000B5E2C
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

		// Token: 0x06001CEB RID: 7403 RVA: 0x000B7CE8 File Offset: 0x000B5EE8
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

		// Token: 0x06001CEC RID: 7404 RVA: 0x000B7DE1 File Offset: 0x000B5FE1
		[o_00__("0730")]
		public void ReadValue()
		{
			if (this.O0.__O_ooo..DataBindings.Count > 0)
			{
				this.O0.__O_ooo..DataBindings[0].ReadValue();
			}
		}

		// Token: 0x17000677 RID: 1655
		// (get) Token: 0x06001CED RID: 7405 RVA: 0x000B7E0C File Offset: 0x000B600C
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

		// Token: 0x17000678 RID: 1656
		// (get) Token: 0x06001CEE RID: 7406 RVA: 0x000B7EA0 File Offset: 0x000B60A0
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

		// Token: 0x17000679 RID: 1657
		// (get) Token: 0x06001CEF RID: 7407 RVA: 0x000B7F28 File Offset: 0x000B6128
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

		// Token: 0x06001CF0 RID: 7408 RVA: 0x000B7FF9 File Offset: 0x000B61F9
		[o_00__("0823")]
		public void SetBounds(int x, int y, int Width, int Height)
		{
			this.O0.__O_ooo..SetBounds(x, y, Width, Height);
		}

		// Token: 0x1700067A RID: 1658
		// (get) Token: 0x06001CF1 RID: 7409 RVA: 0x000B800C File Offset: 0x000B620C
		// (set) Token: 0x06001CF2 RID: 7410 RVA: 0x000B803C File Offset: 0x000B623C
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

		// Token: 0x1700067B RID: 1659
		// (get) Token: 0x06001CF3 RID: 7411 RVA: 0x000B8088 File Offset: 0x000B6288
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

		// Token: 0x1700067C RID: 1660
		// (get) Token: 0x06001CF4 RID: 7412 RVA: 0x000B80EC File Offset: 0x000B62EC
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

		// Token: 0x1700067D RID: 1661
		// (get) Token: 0x06001CF5 RID: 7413 RVA: 0x000B820C File Offset: 0x000B640C
		// (set) Token: 0x06001CF6 RID: 7414 RVA: 0x000B8242 File Offset: 0x000B6442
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

		// Token: 0x06001CF7 RID: 7415 RVA: 0x000B8277 File Offset: 0x000B6477
		[o_00__("3116")]
		public void ShowContextStrip(int x, int y, Strip Strip)
		{
			if (Strip.BaseControl is ContextMenuStrip)
			{
				((ContextMenuStrip)Strip.BaseControl).Show(this.BaseControl, x, y);
			}
		}

		// Token: 0x1700067E RID: 1662
		// (get) Token: 0x06001CF8 RID: 7416 RVA: 0x000B82A0 File Offset: 0x000B64A0
		public Point MousePosition
		{
			get
			{
				return this.O0.__O_ooo.;
			}
		}

		// Token: 0x1700067F RID: 1663
		// (get) Token: 0x06001CF9 RID: 7417 RVA: 0x000B82A8 File Offset: 0x000B64A8
		// (set) Token: 0x06001CFA RID: 7418 RVA: 0x000B82D8 File Offset: 0x000B64D8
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

		// Token: 0x04000C31 RID: 3121
		private Control <<EMPTY_NAME>>;

		// Token: 0x04000C32 RID: 3122
		internal ControlTypeEnum <<EMPTY_NAME>>;

		// Token: 0x04000C33 RID: 3123
		private string <<EMPTY_NAME>>;

		// Token: 0x04000C34 RID: 3124
		internal Form <<EMPTY_NAME>>;

		// Token: 0x04000C35 RID: 3125
		private Point <<EMPTY_NAME>>;
	}
}
