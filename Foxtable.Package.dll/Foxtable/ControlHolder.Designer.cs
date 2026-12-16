using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using C1.Win.C1Command;
using C1.Win.C1Gauge;
using C1.Win.C1Input;
using C1.Win.Map;
using Foxtable.My;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200038D RID: 909
	[DesignerGenerated]
	internal class ControlHolder : UserControl
	{
		// Token: 0x06003A50 RID: 14928 RVA: 0x00193D97 File Offset: 0x00191F97
		[DebuggerNonUserCode]
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.o._o. != null)
			{
				this.o._o..Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06003A51 RID: 14929 RVA: 0x00193DB8 File Offset: 0x00191FB8
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.FocusLabel = new TextBox();
			base.SuspendLayout();
			this.FocusLabel.BackColor = SystemColors.Control;
			this.FocusLabel.BorderStyle = BorderStyle.None;
			this.FocusLabel.Location = new Point(94, 13);
			this.FocusLabel.Name = "FocusLabel";
			this.FocusLabel.Size = new Size(0, 14);
			this.FocusLabel.TabIndex = 0;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			this.BackColor = Color.Transparent;
			base.Controls.Add(this.FocusLabel);
			base.Name = "o.o..0o.";
			base.Size = new Size(164, 48);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x06003A52 RID: 14930 RVA: 0x00193E98 File Offset: 0x00192098
		public ControlHolder()
		{
			base.DockChanged += this.o0Oo0oo000.oO.;
			base.Load += this.Oo0_._.;
			base.Paint += this.O___O__.o__0o.;
			this.OO00_.O.();
			base.SetStyle(ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
			base.SetStyle(ControlStyles.Selectable, false);
			this.BackColor = Color.Transparent;
		}

		// Token: 0x17000CCF RID: 3279
		// (get) Token: 0x06003A53 RID: 14931 RVA: 0x00193F0A File Offset: 0x0019210A
		// (set) Token: 0x06003A54 RID: 14932 RVA: 0x00193F12 File Offset: 0x00192112
		internal virtual TextBox FocusLabel { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1400000D RID: 13
		// (add) Token: 0x06003A55 RID: 14933 RVA: 0x00193F1C File Offset: 0x0019211C
		// (remove) Token: 0x06003A56 RID: 14934 RVA: 0x00193F54 File Offset: 0x00192154
		public event ControlHolder.O0oooO_ ActivatedChanged
		{
			[CompilerGenerated]
			add
			{
				ControlHolder.O0oooO_ o0oooO_ = this.o._o.;
				ControlHolder.O0oooO_ o0oooO_2;
				do
				{
					o0oooO_2 = o0oooO_;
					ControlHolder.O0oooO_ value2 = (ControlHolder.O0oooO_)Delegate.Combine(o0oooO_2, value);
					o0oooO_ = Interlocked.CompareExchange<ControlHolder.O0oooO_>(ref this.o._o., value2, o0oooO_2);
				}
				while (o0oooO_ != o0oooO_2);
			}
			[CompilerGenerated]
			remove
			{
				ControlHolder.O0oooO_ o0oooO_ = this.o._o.;
				ControlHolder.O0oooO_ o0oooO_2;
				do
				{
					o0oooO_2 = o0oooO_;
					ControlHolder.O0oooO_ value2 = (ControlHolder.O0oooO_)Delegate.Remove(o0oooO_2, value);
					o0oooO_ = Interlocked.CompareExchange<ControlHolder.O0oooO_>(ref this.o._o., value2, o0oooO_2);
				}
				while (o0oooO_ != o0oooO_2);
			}
		}

		// Token: 0x1400000E RID: 14
		// (add) Token: 0x06003A57 RID: 14935 RVA: 0x00193F8C File Offset: 0x0019218C
		// (remove) Token: 0x06003A58 RID: 14936 RVA: 0x00193FC4 File Offset: 0x001921C4
		public event ControlHolder.ooooo_o_oo SelectedChanged
		{
			[CompilerGenerated]
			add
			{
				ControlHolder.ooooo_o_oo ooooo_o_oo = this.oo0___0oOo0.o.;
				ControlHolder.ooooo_o_oo ooooo_o_oo2;
				do
				{
					ooooo_o_oo2 = ooooo_o_oo;
					ControlHolder.ooooo_o_oo value2 = (ControlHolder.ooooo_o_oo)Delegate.Combine(ooooo_o_oo2, value);
					ooooo_o_oo = Interlocked.CompareExchange<ControlHolder.ooooo_o_oo>(ref this.oo0___0oOo0.o., value2, ooooo_o_oo2);
				}
				while (ooooo_o_oo != ooooo_o_oo2);
			}
			[CompilerGenerated]
			remove
			{
				ControlHolder.ooooo_o_oo ooooo_o_oo = this.oo0___0oOo0.o.;
				ControlHolder.ooooo_o_oo ooooo_o_oo2;
				do
				{
					ooooo_o_oo2 = ooooo_o_oo;
					ControlHolder.ooooo_o_oo value2 = (ControlHolder.ooooo_o_oo)Delegate.Remove(ooooo_o_oo2, value);
					ooooo_o_oo = Interlocked.CompareExchange<ControlHolder.ooooo_o_oo>(ref this.oo0___0oOo0.o., value2, ooooo_o_oo2);
				}
				while (ooooo_o_oo != ooooo_o_oo2);
			}
		}

		// Token: 0x1400000F RID: 15
		// (add) Token: 0x06003A59 RID: 14937 RVA: 0x00193FFC File Offset: 0x001921FC
		// (remove) Token: 0x06003A5A RID: 14938 RVA: 0x00194034 File Offset: 0x00192234
		public event ControlHolder.OOo_0oOO LockedChanged
		{
			[CompilerGenerated]
			add
			{
				ControlHolder.OOo_0oOO ooo_0oOO = this.o._o.;
				ControlHolder.OOo_0oOO ooo_0oOO2;
				do
				{
					ooo_0oOO2 = ooo_0oOO;
					ControlHolder.OOo_0oOO value2 = (ControlHolder.OOo_0oOO)Delegate.Combine(ooo_0oOO2, value);
					ooo_0oOO = Interlocked.CompareExchange<ControlHolder.OOo_0oOO>(ref this.o._o., value2, ooo_0oOO2);
				}
				while (ooo_0oOO != ooo_0oOO2);
			}
			[CompilerGenerated]
			remove
			{
				ControlHolder.OOo_0oOO ooo_0oOO = this.o._o.;
				ControlHolder.OOo_0oOO ooo_0oOO2;
				do
				{
					ooo_0oOO2 = ooo_0oOO;
					ControlHolder.OOo_0oOO value2 = (ControlHolder.OOo_0oOO)Delegate.Remove(ooo_0oOO2, value);
					ooo_0oOO = Interlocked.CompareExchange<ControlHolder.OOo_0oOO>(ref this.o._o., value2, ooo_0oOO2);
				}
				while (ooo_0oOO != ooo_0oOO2);
			}
		}

		// Token: 0x14000010 RID: 16
		// (add) Token: 0x06003A5B RID: 14939 RVA: 0x0019406C File Offset: 0x0019226C
		// (remove) Token: 0x06003A5C RID: 14940 RVA: 0x001940A4 File Offset: 0x001922A4
		public event ControlHolder.o0oo_OO DockStyleChanged
		{
			[CompilerGenerated]
			add
			{
				ControlHolder.o0oo_OO o0oo_OO = this.o._o.;
				ControlHolder.o0oo_OO o0oo_OO2;
				do
				{
					o0oo_OO2 = o0oo_OO;
					ControlHolder.o0oo_OO value2 = (ControlHolder.o0oo_OO)Delegate.Combine(o0oo_OO2, value);
					o0oo_OO = Interlocked.CompareExchange<ControlHolder.o0oo_OO>(ref this.o._o., value2, o0oo_OO2);
				}
				while (o0oo_OO != o0oo_OO2);
			}
			[CompilerGenerated]
			remove
			{
				ControlHolder.o0oo_OO o0oo_OO = this.o._o.;
				ControlHolder.o0oo_OO o0oo_OO2;
				do
				{
					o0oo_OO2 = o0oo_OO;
					ControlHolder.o0oo_OO value2 = (ControlHolder.o0oo_OO)Delegate.Remove(o0oo_OO2, value);
					o0oo_OO = Interlocked.CompareExchange<ControlHolder.o0oo_OO>(ref this.o._o., value2, o0oo_OO2);
				}
				while (o0oo_OO != o0oo_OO2);
			}
		}

		// Token: 0x06003A5D RID: 14941 RVA: 0x001940DC File Offset: 0x001922DC
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			ControlHolder.o0oo_OO o0oo_OO = this.o._o.;
			if (o0oo_OO != null)
			{
				o0oo_OO(this);
			}
		}

		// Token: 0x17000CD0 RID: 3280
		// (get) Token: 0x06003A5E RID: 14942 RVA: 0x001940FA File Offset: 0x001922FA
		[Browsable(false)]
		public string DisplayName
		{
			get
			{
				return base.Name;
			}
		}

		// Token: 0x06003A5F RID: 14943 RVA: 0x00194104 File Offset: 0x00192304
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			O_O value = new O_O(O0__O00o0o.O0_O.0.);
			base.Controls.Add(value);
			value = new O_O(O0__O00o0o.o_o_._O.);
			base.Controls.Add(value);
			value = new O_O(O0__O00o0o.oo__oOO0_o.0.);
			base.Controls.Add(value);
			value = new O_O(O0__O00o0o.o_0_00_._00.);
			base.Controls.Add(value);
			value = new O_O(O0__O00o0o.O_o_O_o0oO0.O_.);
			base.Controls.Add(value);
			value = new O_O(O0__O00o0o.OO._O0.);
			base.Controls.Add(value);
			value = new O_O(O0__O00o0o.OO_.OoOOO___O0.);
			base.Controls.Add(value);
			value = new O_O(O0__O00o0o.OO.o_O_.);
			base.Controls.Add(value);
			this.oo0___0oOo0.o. = new oo0Oo0Oo();
			base.Controls.Add(this.oo0___0oOo0.o.);
			base.TabIndexChanged += this.oo0___0oOo0.o..O0.00ooO0OO.;
			this.FocusLabel.SendToBack();
		}

		// Token: 0x17000CD1 RID: 3281
		// (get) Token: 0x06003A60 RID: 14944 RVA: 0x001941E7 File Offset: 0x001923E7
		// (set) Token: 0x06003A61 RID: 14945 RVA: 0x001941EF File Offset: 0x001923EF
		public string Key
		{
			get
			{
				return this.o._o.;
			}
			set
			{
				this.o._o. = value;
			}
		}

		// Token: 0x17000CD2 RID: 3282
		// (get) Token: 0x06003A62 RID: 14946 RVA: 0x001941F8 File Offset: 0x001923F8
		// (set) Token: 0x06003A63 RID: 14947 RVA: 0x00194200 File Offset: 0x00192400
		public DataRow DataRow
		{
			get
			{
				return this.Oo0Ooo00.0__.;
			}
			set
			{
				this.Oo0Ooo00.0__. = value;
			}
		}

		// Token: 0x17000CD3 RID: 3283
		// (get) Token: 0x06003A64 RID: 14948 RVA: 0x00194209 File Offset: 0x00192409
		// (set) Token: 0x06003A65 RID: 14949 RVA: 0x00194214 File Offset: 0x00192414
		public bool Activated
		{
			get
			{
				return this.Oo0Ooo00.0__.;
			}
			set
			{
				if (this.Oo0Ooo00.0__. != value)
				{
					if (value)
					{
						O_0_OoOoO.oo_._0o.(base.FindForm().Controls);
					}
					this.Oo0Ooo00.0__. = value;
					ControlHolder.O0oooO_ o0oooO_ = this.o._o.;
					if (o0oooO_ != null)
					{
						o0oooO_(this);
					}
					if (value)
					{
						this.FocusLabel.Focus();
					}
				}
			}
		}

		// Token: 0x17000CD4 RID: 3284
		// (get) Token: 0x06003A66 RID: 14950 RVA: 0x00194265 File Offset: 0x00192465
		// (set) Token: 0x06003A67 RID: 14951 RVA: 0x00194270 File Offset: 0x00192470
		public bool Selected
		{
			get
			{
				return this.o_0_o.O_.;
			}
			set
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
					if (this.o_0_o.O_. == value)
					{
						goto IL_E6;
					}
					IL_15:
					num2 = 4;
					this.o_0_o.O_. = value;
					IL_1E:
					num2 = 5;
					ControlHolder.ooooo_o_oo ooooo_o_oo = this.oo0___0oOo0.o.;
					if (ooooo_o_oo != null)
					{
						ooooo_o_oo(this);
					}
					IL_31:
					num2 = 6;
					if (!(!value & this.Activated))
					{
						goto IL_53;
					}
					IL_40:
					num2 = 7;
					O_0_OoOoO.o000o.0__0.(base.FindForm().Controls);
					IL_53:
					num2 = 8;
					this.Activated = value;
					IL_5C:
					num2 = 9;
					if (!value)
					{
						goto IL_B1;
					}
					IL_62:
					num2 = 10;
					if (!(base.Parent is O000O00Oo__oO))
					{
						goto IL_B1;
					}
					IL_72:
					num2 = 11;
					C1DockingTab c1DockingTab = (C1DockingTab)base.Parent.Parent;
					IL_87:
					num2 = 12;
					if (c1DockingTab.SelectedTab == base.Parent)
					{
						goto IL_AE;
					}
					IL_99:
					num2 = 13;
					c1DockingTab.SelectedTab = (O000O00Oo__oO)base.Parent;
					IL_AE:
					c1DockingTab = null;
					IL_B1:
					num2 = 15;
					if (this.ControlType != ControlTypeEnum.Line)
					{
						goto IL_E6;
					}
					IL_BE:
					num2 = 16;
					if (!value)
					{
						goto IL_DD;
					}
					IL_C4:
					num2 = 17;
					((o\u3002\u3002\u3002\u3002\u3000\u3002)base.FindForm()).Oo_O._O0..Add(this);
					IL_DD:
					num2 = 18;
					base.Invalidate();
					IL_E6:
					goto IL_184;
					IL_EB:
					int num3 = num4 + 1;
					num4 = 0;
					@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
					IL_145:
					goto IL_179;
					IL_147:
					num4 = num2;
					@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
					IL_157:;
				}
				catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
				{
					Exception ex = (Exception)obj2;
					goto IL_147;
				}
				IL_179:
				throw ProjectData.CreateProjectError(-2146828237);
				IL_184:
				if (num4 != 0)
				{
					ProjectData.ClearProjectError();
				}
			}
		}

		// Token: 0x17000CD5 RID: 3285
		// (get) Token: 0x06003A68 RID: 14952 RVA: 0x00194428 File Offset: 0x00192628
		// (set) Token: 0x06003A69 RID: 14953 RVA: 0x00194430 File Offset: 0x00192630
		public bool Locked
		{
			get
			{
				return this.ooO._O_oOOooo.;
			}
			set
			{
				this.ooO._O_oOOooo. = value;
				ControlHolder.OOo_0oOO ooo_0oOO = this.o._o.;
				if (ooo_0oOO != null)
				{
					ooo_0oOO(this);
				}
			}
		}

		// Token: 0x17000CD6 RID: 3286
		// (get) Token: 0x06003A6A RID: 14954 RVA: 0x00194455 File Offset: 0x00192655
		// (set) Token: 0x06003A6B RID: 14955 RVA: 0x0019445D File Offset: 0x0019265D
		public ControlTypeEnum ControlType
		{
			get
			{
				return this.Oo0Ooo00.0__.;
			}
			set
			{
				this.Oo0Ooo00.0__. = value;
			}
		}

		// Token: 0x17000CD7 RID: 3287
		// (get) Token: 0x06003A6C RID: 14956 RVA: 0x00194468 File Offset: 0x00192668
		public bool IsContainer
		{
			get
			{
				ControlTypeEnum controlTypeEnum = this.ControlType;
				if (controlTypeEnum <= ControlTypeEnum.TreeView)
				{
					if (controlTypeEnum != ControlTypeEnum.TopicBar && controlTypeEnum - ControlTypeEnum.GroupBox > 5)
					{
						goto IL_55;
					}
				}
				else if (controlTypeEnum != ControlTypeEnum.NavBar)
				{
					switch (controlTypeEnum)
					{
					case ControlTypeEnum.FilterTree:
					case ControlTypeEnum.LoadTree:
					case ControlTypeEnum.InlineTree:
					case ControlTypeEnum.LayersTree:
					case ControlTypeEnum.Gauges:
					case ControlTypeEnum.GanttView:
					case ControlTypeEnum.Map:
						break;
					case ControlTypeEnum.FontPicker:
					case ControlTypeEnum.ColorPicker:
					case ControlTypeEnum.PDFViewer:
						goto IL_55;
					default:
						goto IL_55;
					}
				}
				return true;
				IL_55:
				return false;
			}
		}

		// Token: 0x17000CD8 RID: 3288
		// (get) Token: 0x06003A6D RID: 14957 RVA: 0x001944CD File Offset: 0x001926CD
		// (set) Token: 0x06003A6E RID: 14958 RVA: 0x001944D8 File Offset: 0x001926D8
		public Control ChildControl
		{
			get
			{
				return this.OOo_o_0oO.o.;
			}
			set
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
					this.OOo_o_0oO.o. = value;
					IL_10:
					num2 = 3;
					this.OOo_o_0oO.o..Dock = DockStyle.Fill;
					IL_1E:
					num2 = 4;
					if (this.ChildControl.GetType() != typeof(C1TextBox) && !(this.ChildControl is C1DropDownControl))
					{
						goto IL_59;
					}
					IL_44:
					num2 = 5;
					base.Height = this.OOo_o_0oO.o..Height;
					goto IL_76;
					IL_59:
					num2 = 7;
					if (!this.IsFixedHeight)
					{
						goto IL_76;
					}
					IL_63:
					num2 = 8;
					base.Height = this.OOo_o_0oO.o..Height;
					IL_76:
					num2 = 9;
					if (!this.IsFixedWidth)
					{
						goto IL_95;
					}
					IL_81:
					num2 = 10;
					base.Width = this.OOo_o_0oO.o..Width;
					IL_95:
					num2 = 11;
					this.OOo_o_0oO.o..Resize += this.oOOO.oO0.;
					IL_AF:
					num2 = 12;
					if (!(this.OOo_o_0oO.o. is C1TextBox))
					{
						goto IL_DE;
					}
					IL_BF:
					num2 = 13;
					((C1TextBox)this.OOo_o_0oO.o.).MultilineChanged += this.O.0_oo.;
					IL_DE:
					num2 = 14;
					if (!(this.OOo_o_0oO.o. is C1TextBox) && !(this.OOo_o_0oO.o. is C1DropDownControl))
					{
						goto IL_115;
					}
					IL_FB:
					num2 = 15;
					this.OOo_o_0oO.o..FontChanged += this.Oo.0Oo0_.;
					IL_115:
					num2 = 16;
					ControlTypeEnum controlTypeEnum = this.ControlType;
					if (controlTypeEnum <= ControlTypeEnum.TreeView)
					{
						if (controlTypeEnum - ControlTypeEnum.GroupBox <= 2 || controlTypeEnum - ControlTypeEnum.TabControl <= 1)
						{
							goto IL_184;
						}
					}
					else
					{
						if (controlTypeEnum == ControlTypeEnum.NavBar)
						{
							goto IL_184;
						}
						switch (controlTypeEnum)
						{
						case ControlTypeEnum.FilterTree:
						case ControlTypeEnum.LoadTree:
						case ControlTypeEnum.InlineTree:
						case ControlTypeEnum.LayersTree:
						case ControlTypeEnum.Gauges:
						case ControlTypeEnum.GanttView:
						case ControlTypeEnum.Map:
							goto IL_184;
						}
					}
					IL_16A:
					num2 = 19;
					this.OOo_o_0oO.o..Enter += this.oo_O0_O_ooo._.;
					IL_184:
					num2 = 21;
					if (this.ControlType != ControlTypeEnum.TreeView)
					{
						goto IL_206;
					}
					IL_191:
					num2 = 22;
					base.Controls.Add(new Ooo0___());
					IL_1A4:
					num2 = 23;
					((TreeView)this.ChildControl).AfterSelect += this.Oo0Ooo00.0__.;
					IL_1C3:
					num2 = 24;
					((TreeView)this.ChildControl).AfterLabelEdit += this.OO._O.;
					IL_1E2:
					num2 = 25;
					((TreeView)this.ChildControl).BeforeLabelEdit += this.Oo0Ooo00.0__.;
					goto IL_33B;
					IL_206:
					num2 = 27;
					if (this.ControlType != ControlTypeEnum.SplitContainer)
					{
						goto IL_256;
					}
					IL_213:
					num2 = 28;
					((SplitContainer)this.ChildControl).SplitterMoving += this.O._O__.;
					IL_232:
					num2 = 29;
					((SplitContainer)this.ChildControl).SplitterMoved += this.O._O__.;
					goto IL_33B;
					IL_256:
					num2 = 31;
					if (this.ControlType != ControlTypeEnum.TabControl)
					{
						goto IL_2B9;
					}
					IL_263:
					num2 = 32;
					base.Controls.Add(new Ooo00___oo0o());
					IL_276:
					num2 = 33;
					((C1DockingTab)this.OOo_o_0oO.o.).SelectedIndexChanging += this.O.Oo.;
					IL_295:
					num2 = 34;
					((C1DockingTab)this.OOo_o_0oO.o.).SelectedIndexChanged += this.o_O_.0o_.;
					goto IL_33B;
					IL_2B9:
					num2 = 36;
					if (this.ControlType != ControlTypeEnum.NavBar)
					{
						goto IL_2FA;
					}
					IL_2C6:
					num2 = 37;
					base.Controls.Add(new o0_O());
					IL_2D9:
					num2 = 38;
					((C1NavBar)this.OOo_o_0oO.o.).SelectedPanelChanged += this.O.o_0_oo_OO.;
					goto IL_33B;
					IL_2FA:
					num2 = 40;
					if (this.ControlType != ControlTypeEnum.Gauges)
					{
						goto IL_31C;
					}
					IL_307:
					num2 = 41;
					base.Controls.Add(new O__OOo000());
					goto IL_33B;
					IL_31C:
					num2 = 43;
					if (this.ControlType != ControlTypeEnum.TopicBar)
					{
						goto IL_33B;
					}
					IL_328:
					num2 = 44;
					base.Controls.Add(new OOOo__0o());
					IL_33B:
					num2 = 45;
					if (!O00O0_oo_.O__o00o0.Ooo..PropertyIsValid)
					{
						goto IL_3FF;
					}
					IL_34D:
					num2 = 46;
					if (!this.IsContainer)
					{
						goto IL_38E;
					}
					IL_358:
					num2 = 47;
					oo_0 value2 = new oo_0();
					IL_362:
					num2 = 48;
					base.Controls.Add(value2);
					IL_372:
					num2 = 49;
					this.OOo_o_0oO.o..MouseDown += this.O___O__.o__0o.;
					goto IL_3FF;
					IL_38E:
					num2 = 51;
					this.OOo_o_0oO.o..MouseDown += this.o_oOo00.OoOOO.;
					IL_3A8:
					num2 = 52;
					this.OOo_o_0oO.o..MouseMove += this.Oo.0Oo0_.;
					IL_3C2:
					num2 = 53;
					this.OOo_o_0oO.o..MouseUp += this.oOOO.oO0.;
					IL_3DC:
					num2 = 54;
					if (this.OOo_o_0oO.o. is WebBrowser)
					{
						goto IL_3FF;
					}
					IL_3EC:
					num2 = 55;
					this.OOo_o_0oO.o..Cursor = Cursors.SizeAll;
					IL_3FF:
					num2 = 56;
					base.Controls.Add(this.OOo_o_0oO.o.);
					IL_413:
					goto IL_549;
					IL_418:
					int num3 = num4 + 1;
					num4 = 0;
					@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
					IL_50A:
					goto IL_53E;
					IL_50C:
					num4 = num2;
					@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
					IL_51C:;
				}
				catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
				{
					Exception ex = (Exception)obj2;
					goto IL_50C;
				}
				IL_53E:
				throw ProjectData.CreateProjectError(-2146828237);
				IL_549:
				if (num4 != 0)
				{
					ProjectData.ClearProjectError();
				}
			}
		}

		// Token: 0x17000CD9 RID: 3289
		// (get) Token: 0x06003A6F RID: 14959 RVA: 0x00194A54 File Offset: 0x00192C54
		public bool IsFixedWidth
		{
			get
			{
				if (this.ChildControl.GetType() == typeof(C1Label))
				{
					if (this.ChildControl.AutoSize)
					{
						return true;
					}
				}
				else if (this.ChildControl.GetType() == typeof(TrackBar) && ((TrackBar)this.ChildControl).Orientation == Orientation.Vertical)
				{
					return true;
				}
				bool result;
				if (this.ChildControl.GetType() == typeof(O_00_0))
				{
					result = true;
				}
				else if (this.ChildControl is MonthCalendar)
				{
					result = true;
				}
				return result;
			}
		}

		// Token: 0x17000CDA RID: 3290
		// (get) Token: 0x06003A70 RID: 14960 RVA: 0x00194AE4 File Offset: 0x00192CE4
		public bool IsFixedHeight
		{
			get
			{
				bool result;
				if ((this.ChildControl.GetType() == typeof(C1Label) || this.ChildControl.GetType() == typeof(CheckBox)) && this.ChildControl.AutoSize)
				{
					result = true;
				}
				else if (this.ChildControl.GetType() == typeof(C1TextBox) && !((C1TextBox)this.ChildControl).Multiline)
				{
					result = true;
				}
				else if (this.ChildControl is C1DropDownControl)
				{
					result = true;
				}
				else if (this.ChildControl is MonthCalendar)
				{
					result = true;
				}
				else if (this.ChildControl.GetType() == typeof(TrackBar) && ((TrackBar)this.ChildControl).Orientation == Orientation.Horizontal)
				{
					result = true;
				}
				else if (this.ChildControl.GetType() == typeof(O_00_0))
				{
					result = true;
				}
				return result;
			}
		}

		// Token: 0x17000CDB RID: 3291
		// (get) Token: 0x06003A71 RID: 14961 RVA: 0x00194BCC File Offset: 0x00192DCC
		public ControlHolder ParentHolder
		{
			get
			{
				ControlHolder result;
				if (base.Parent is O_o_00Oo00o)
				{
					result = (ControlHolder)base.Parent.Parent.Parent.Parent;
				}
				else if (base.Parent is oo_0oooo0o)
				{
					result = (ControlHolder)base.Parent.Parent.Parent;
				}
				else if (base.Parent is Panel | base.Parent is GroupBox | base.Parent is C1Gauge | base.Parent is C1Map)
				{
					result = (ControlHolder)base.Parent.Parent;
				}
				else if (base.Parent.Parent is CustomPictureBox)
				{
					result = (ControlHolder)base.Parent.Parent.Parent;
				}
				else if (base.Parent is C1DockingTabPage)
				{
					result = (ControlHolder)base.Parent.Parent.Parent;
				}
				else
				{
					result = null;
				}
				return result;
			}
		}

		// Token: 0x06003A72 RID: 14962 RVA: 0x00194CD0 File Offset: 0x00192ED0
		protected override void OnParentChanged(EventArgs e)
		{
			int num;
			int num5;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				IL_09:
				num2 = 3;
				base.OnParentChanged(e);
				IL_12:
				num2 = 4;
				if (base.FindForm() == null)
				{
					goto IL_5A8;
				}
				IL_1F:
				num2 = 6;
				if (base.Parent != base.FindForm())
				{
					goto IL_62;
				}
				IL_2F:
				num2 = 7;
				this.DataRow["ParentKey"] = RuntimeHelpers.GetObjectValue(((o\u3002\u3002\u3002\u3002\u3000\u3002)base.FindForm()).O._0oO_O0__o.["Key"]);
				goto IL_80;
				IL_62:
				num2 = 9;
				this.DataRow["ParentKey"] = this.ParentHolder.Key;
				IL_80:
				num2 = 10;
				if (this.a == 1)
				{
					goto IL_5A8;
				}
				IL_8F:
				num2 = 12;
				this.a = 1;
				IL_99:
				num2 = 13;
				this.ChildControl.Click += this.Oo_.o0_00OoO0.;
				IL_B3:
				num2 = 14;
				if (!(this.ControlType == ControlTypeEnum.GroupBox | this.ControlType == ControlTypeEnum.Panel | this.ControlType == ControlTypeEnum.Gauges | this.ControlType == ControlTypeEnum.Map))
				{
					goto IL_18D;
				}
				IL_E6:
				num2 = 15;
				o\u3002\u3002\u3002\u3002\u3000\u3002 @object = (o\u3002\u3002\u3002\u3002\u3000\u3002)base.FindForm();
				IL_F5:
				num2 = 16;
				this.ChildControl.MouseDown += @object.o_.0__.;
				IL_10F:
				num2 = 17;
				this.ChildControl.MouseMove += @object.o_0.00000Oo_o.;
				IL_129:
				num2 = 18;
				this.ChildControl.MouseUp += @object.O.OOO__o.;
				IL_143:
				num2 = 19;
				this.ChildControl.AllowDrop = true;
				IL_152:
				num2 = 20;
				this.ChildControl.DragEnter += @object.oO0O0_oo.0o.;
				IL_16C:
				num2 = 21;
				this.ChildControl.DragDrop += @object.o__o000._.;
				IL_186:
				@object = null;
				goto IL_576;
				IL_18D:
				num2 = 24;
				if (this.ControlType != ControlTypeEnum.PictureBox)
				{
					goto IL_25E;
				}
				IL_19D:
				num2 = 25;
				PictureBox pictureBox = ((CustomPictureBox)this.ChildControl).PictureBox1;
				IL_1B2:
				num2 = 26;
				o\u3002\u3002\u3002\u3002\u3000\u3002 object2 = (o\u3002\u3002\u3002\u3002\u3000\u3002)base.FindForm();
				IL_1C2:
				num2 = 27;
				pictureBox.MouseDown += this.O___O__.o__0o.;
				IL_1D8:
				num2 = 28;
				pictureBox.MouseDown += object2.o_.0__.;
				IL_1EF:
				num2 = 29;
				pictureBox.MouseMove += object2.o_0.00000Oo_o.;
				IL_206:
				num2 = 30;
				pictureBox.MouseUp += object2.O.OOO__o.;
				IL_21D:
				num2 = 31;
				pictureBox.AllowDrop = true;
				IL_228:
				num2 = 32;
				pictureBox.DragEnter += object2.oO0O0_oo.0o.;
				IL_23F:
				num2 = 33;
				pictureBox.DragDrop += object2.o__o000._.;
				IL_256:
				object2 = null;
				goto IL_576;
				IL_25E:
				num2 = 36;
				if (this.ControlType != ControlTypeEnum.SplitContainer)
				{
					goto IL_43A;
				}
				IL_26E:
				num2 = 37;
				OOo__0ooOOO ooo__0ooOOO = (OOo__0ooOOO)this.ChildControl;
				IL_27E:
				num2 = 38;
				o\u3002\u3002\u3002\u3002\u3000\u3002 object3 = (o\u3002\u3002\u3002\u3002\u3000\u3002)base.FindForm();
				IL_28E:
				num2 = 39;
				ooo__0ooOOO.O_00oOOOo.oO0.().Click += this.Oo_.o0_00OoO0.;
				IL_2A9:
				num2 = 40;
				ooo__0ooOOO.O_00oOOOo.oO0.().MouseDown += this.O___O__.o__0o.;
				IL_2C4:
				num2 = 41;
				ooo__0ooOOO.O_00oOOOo.oO0.().MouseDown += object3.o_.0__.;
				IL_2E0:
				num2 = 42;
				ooo__0ooOOO.O_00oOOOo.oO0.().MouseMove += object3.o_0.00000Oo_o.;
				IL_2FC:
				num2 = 43;
				ooo__0ooOOO.O_00oOOOo.oO0.().MouseUp += object3.O.OOO__o.;
				IL_318:
				num2 = 44;
				ooo__0ooOOO.O_00oOOOo.oO0.().AllowDrop = true;
				IL_328:
				num2 = 45;
				ooo__0ooOOO.O_00oOOOo.oO0.().DragEnter += object3.oO0O0_oo.0o.;
				IL_344:
				num2 = 46;
				ooo__0ooOOO.O_00oOOOo.oO0.().DragDrop += object3.o__o000._.;
				IL_360:
				num2 = 47;
				ooo__0ooOOO.O.0_O0_.().Click += this.Oo_.o0_00OoO0.;
				IL_37B:
				num2 = 48;
				ooo__0ooOOO.O.0_O0_.().MouseDown += this.O___O__.o__0o.;
				IL_396:
				num2 = 49;
				ooo__0ooOOO.O.0_O0_.().MouseDown += object3.o_.0__.;
				IL_3B2:
				num2 = 50;
				ooo__0ooOOO.O.0_O0_.().MouseMove += object3.o_0.00000Oo_o.;
				IL_3CE:
				num2 = 51;
				ooo__0ooOOO.O.0_O0_.().MouseUp += object3.O.OOO__o.;
				IL_3EA:
				num2 = 52;
				ooo__0ooOOO.O.0_O0_.().AllowDrop = true;
				IL_3FA:
				num2 = 53;
				ooo__0ooOOO.O.0_O0_.().DragEnter += object3.oO0O0_oo.0o.;
				IL_416:
				num2 = 54;
				ooo__0ooOOO.O.0_O0_.().DragDrop += object3.o__o000._.;
				IL_432:
				object3 = null;
				goto IL_576;
				IL_43A:
				num2 = 57;
				if (this.ControlType != ControlTypeEnum.TabControl)
				{
					goto IL_4B3;
				}
				IL_447:
				num2 = 58;
				if (((C1DockingTab)this.ChildControl).TabPages.Count != 0)
				{
					goto IL_576;
				}
				IL_464:
				num2 = 59;
				this.O.0_oo.().Text = "Page1";
				IL_477:
				num2 = 60;
				this.O.0_oo.().Text = "Page2";
				IL_48A:
				num2 = 61;
				this.O.0_oo.().Text = "Page3";
				IL_49D:
				num2 = 62;
				C1DockingTab c1DockingTab = (C1DockingTab)this.ChildControl;
				IL_4AC:
				goto IL_576;
				IL_4B3:
				num2 = 65;
				if (this.ControlType != ControlTypeEnum.NavBar)
				{
					goto IL_576;
				}
				IL_4C3:
				num2 = 66;
				if (((C1NavBar)this.ChildControl).Panels.Count != 0)
				{
					goto IL_576;
				}
				IL_4E0:
				num2 = 67;
				string[] array = "日历|联系人|任务".Split(new char[]
				{
					'|'
				});
				IL_4FA:
				num2 = 68;
				int num3 = 1;
				do
				{
					IL_500:
					num2 = 69;
					oo_0oooo0o a_ = this.o_O.0.();
					IL_50B:
					num2 = 70;
					CustomNavBarPanelProperty customNavBarPanelProperty = new CustomNavBarPanelProperty(a_);
					IL_517:
					num2 = 71;
					customNavBarPanelProperty.ButtonText = array[num3 - 1];
					IL_528:
					num2 = 72;
					customNavBarPanelProperty.ButtonImageFile = "240" + Conversions.ToString(num3) + ".ico";
					IL_548:
					num2 = 73;
					customNavBarPanelProperty.ButtonSmallImageFile = "160" + Conversions.ToString(num3) + ".ico";
					IL_568:
					num2 = 74;
					num3++;
				}
				while (num3 <= 3);
				IL_576:
				num2 = 75;
				if (Operators.CompareString(OO_00oOO.BaseMainForm.GetType().Name, OO_00oOO.BaseMainForm.Name, true) != 0)
				{
					goto IL_5A8;
				}
				IL_59A:
				num2 = 76;
				base.Controls.Clear();
				IL_5A8:
				goto IL_72E;
				IL_5AD:
				int num4 = num5 + 1;
				num5 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num4);
				IL_6EF:
				goto IL_723;
				IL_6F1:
				num5 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_701:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num5 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_6F1;
			}
			IL_723:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_72E:
			if (num5 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06003A73 RID: 14963 RVA: 0x00195430 File Offset: 0x00193630
		private void <<EMPTY_NAME>>(object A_0, MouseEventArgs A_1)
		{
			if (A_1.Button == MouseButtons.Left)
			{
				if (Control.ModifierKeys == Keys.Control)
				{
					this.Selected = !this.Selected;
					return;
				}
				if (this.Selected)
				{
					this.Activated = true;
					return;
				}
				O_0_OoOoO.O__.0o_0.(base.FindForm().Controls);
				this.Selected = true;
			}
		}

		// Token: 0x06003A74 RID: 14964 RVA: 0x0019548D File Offset: 0x0019368D
		public void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
		}

		// Token: 0x06003A75 RID: 14965 RVA: 0x00195490 File Offset: 0x00193690
		public void <<EMPTY_NAME>>(object A_0, MouseEventArgs A_1)
		{
			int num;
			int num4;
			object obj2;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				this.o0OOOO._o00O. = base.Location;
				IL_15:
				num2 = 3;
				if (A_1.Button != MouseButtons.Left)
				{
					goto IL_15C;
				}
				IL_27:
				num2 = 4;
				if (Control.ModifierKeys != Keys.Control)
				{
					goto IL_48;
				}
				IL_35:
				num2 = 5;
				this.Selected = !this.Selected;
				goto IL_7A;
				IL_48:
				num2 = 7;
				if (!this.Selected)
				{
					goto IL_5D;
				}
				IL_52:
				num2 = 8;
				this.Activated = true;
				goto IL_7A;
				IL_5D:
				num2 = 10;
				O_0_OoOoO.O__.0o_0.(base.FindForm().Controls);
				IL_70:
				num2 = 11;
				this.Selected = true;
				IL_7A:
				num2 = 12;
				this.oo0___0oOo0.o. = base.Parent;
				IL_89:
				num2 = 13;
				this.oo0___0oOo0.o. = new Point(A_1.X, A_1.Y);
				IL_A3:
				num2 = 14;
				this.o0.Oo0o_oO. = new Point(A_1.X, A_1.Y);
				IL_BD:
				num2 = 15;
				this.o._o. = new O00(base.Parent);
				IL_D1:
				num2 = 16;
				this.DynamicKey = ShareLibriay.GetRandString(8);
				IL_E0:
				num2 = 17;
				IEnumerator enumerator = base.Parent.Controls.GetEnumerator();
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					Control control = (Control)obj;
					IL_103:
					num2 = 18;
					if (control is ControlHolder)
					{
						IL_10F:
						num2 = 19;
						((ControlHolder)control).DynamicKey = this.DynamicKey;
						IL_124:
						num2 = 20;
						this.o._o..O.__0O_00O.((ControlHolder)control);
					}
					IL_139:
					num2 = 21;
				}
				IL_144:
				num2 = 22;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
					goto IL_170;
				}
				goto IL_170;
				IL_15C:
				num2 = 24;
				this.o._o. = null;
				IL_166:
				num2 = 25;
				this.oOOO_0.___o_00. = false;
				IL_170:
				goto IL_22A;
				IL_175:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_1EB:
				goto IL_21F;
				IL_1ED:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_1FD:;
			}
			catch when (endfilter(obj2 is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj3;
				goto IL_1ED;
			}
			IL_21F:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_22A:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06003A76 RID: 14966 RVA: 0x001956EC File Offset: 0x001938EC
		public void <<EMPTY_NAME>>(object A_0, MouseEventArgs A_1)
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
				if (A_1.Button != MouseButtons.Left)
				{
					goto IL_221;
				}
				IL_19:
				num2 = 3;
				if (this.oOOO_0.___o_00.)
				{
					goto IL_7F;
				}
				IL_23:
				num2 = 4;
				Point point = new Point(this.oo0___0oOo0.o..X - A_1.X, this.oo0___0oOo0.o..Y - A_1.Y);
				IL_50:
				num2 = 5;
				if (Math.Abs(point.X) < 3 & Math.Abs(point.Y) < 3)
				{
					goto IL_221;
				}
				IL_76:
				num2 = 8;
				this.oOOO_0.___o_00. = true;
				IL_7F:
				num2 = 9;
				Point point2 = new Point(A_1.X, A_1.Y);
				IL_95:
				num2 = 10;
				if (!this.Activated)
				{
					goto IL_DF;
				}
				IL_A0:
				num2 = 11;
				O_0_OoOoO.O__o0O__oO._.(base.Parent.Controls, point2.X - this.o0.Oo0o_oO..X, point2.Y - this.o0.Oo0o_oO..Y, this.DynamicKey);
				IL_DF:
				num2 = 12;
				((O\u3000\u3002\u3000\u3000\u3000o\u3002\u3002\u3002)base.FindForm().MdiParent).Oo_.Oo_OO_0__O.().Refresh();
				IL_FC:
				num2 = 13;
				if (Control.ModifierKeys == Keys.Shift)
				{
					goto IL_1CA;
				}
				IL_10E:
				num2 = 14;
				Control control = this.OO00_.O.(((Control)A_0).PointToScreen(new Point(A_1.X, A_1.Y)), base.FindForm(), this, true);
				IL_13C:
				num2 = 15;
				if (control != null)
				{
					goto IL_14C;
				}
				IL_142:
				num2 = 16;
				control = base.FindForm();
				IL_14C:
				num2 = 17;
				control.Refresh();
				IL_155:
				num2 = 18;
				if (base.Parent == control)
				{
					goto IL_1CA;
				}
				IL_161:
				num2 = 19;
				Point p = base.Parent.PointToScreen(base.Location);
				IL_177:
				num2 = 20;
				p = control.PointToClient(p);
				IL_184:
				num2 = 21;
				int a_ = p.X - base.Location.X;
				IL_1A0:
				num2 = 22;
				int a_2 = p.Y - base.Location.Y;
				IL_1BC:
				num2 = 23;
				this.O._O__.(control, a_, a_2);
				IL_1CA:
				num2 = 24;
				if (base.Parent != this.oo0___0oOo0.o.)
				{
					goto IL_1F0;
				}
				IL_1DB:
				num2 = 25;
				((Control)A_0).Cursor = Cursors.SizeAll;
				goto IL_221;
				IL_1F0:
				num2 = 27;
				((Control)A_0).Cursor = new Cursor(c.oo0o__o00O._.().FileSystem.GetParentPath(Application.ExecutablePath) + "\\Images\\DRAGMOVE.CUR");
				IL_221:
				goto IL_2E3;
				IL_226:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_2A4:
				goto IL_2D8;
				IL_2A6:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_2B6:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_2A6;
			}
			IL_2D8:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_2E3:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06003A77 RID: 14967 RVA: 0x00195A00 File Offset: 0x00193C00
		public void <<EMPTY_NAME>>(object A_0, MouseEventArgs A_1)
		{
			if (((Control)A_0).Cursor != Cursors.SizeAll)
			{
				((Control)A_0).Cursor = Cursors.SizeAll;
			}
			if (this.oOOO_0.___o_00.)
			{
				this.oOOO_0.___o_00. = false;
			}
			if (this.o0OOOO._o00O. != base.Location && this.o._o. != null)
			{
				((o\u3002\u3002\u3002\u3002\u3000\u3002)base.FindForm()).oooOOO.o..Add(this.o._o.);
				this.o._o. = null;
			}
		}

		// Token: 0x06003A78 RID: 14968 RVA: 0x00195A80 File Offset: 0x00193C80
		private void <<EMPTY_NAME>>(Control A_0, int A_1, int A_2)
		{
			List<ControlHolder> list = new List<ControlHolder>();
			try
			{
				foreach (object obj in base.Parent.Controls)
				{
					Control control = (Control)obj;
					if (control is ControlHolder)
					{
						ControlHolder controlHolder = (ControlHolder)control;
						if (controlHolder.Selected & Operators.CompareString(controlHolder.DynamicKey, this.DynamicKey, true) == 0)
						{
							list.Add((ControlHolder)control);
						}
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
			try
			{
				foreach (Control control in list)
				{
					ControlHolder controlHolder2 = (ControlHolder)control;
					controlHolder2.Parent = A_0;
					controlHolder2.Location = new Point(controlHolder2.Location.X + A_1, controlHolder2.Location.Y + A_2);
				}
			}
			finally
			{
				List<ControlHolder>.Enumerator enumerator2;
				((IDisposable)enumerator2).Dispose();
			}
		}

		// Token: 0x06003A79 RID: 14969 RVA: 0x00195B98 File Offset: 0x00193D98
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.FocusLabel.Focus();
		}

		// Token: 0x06003A7A RID: 14970 RVA: 0x00195BA8 File Offset: 0x00193DA8
		public Control <<EMPTY_NAME>>(Point A_0, Control A_1, ControlHolder A_2, bool A_3)
		{
			int num;
			Control result;
			int num4;
			object obj2;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				if (A_2.ParentHolder == null || !A_3)
				{
					goto IL_6C;
				}
				IL_17:
				num2 = 3;
				if (!A_2.Parent.ClientRectangle.Contains(A_2.Parent.PointToClient(A_0)))
				{
					goto IL_6C;
				}
				IL_3B:
				num2 = 4;
				Control control = this.OO00_.O.(A_0, A_2.Parent, A_2, false);
				IL_4E:
				num2 = 5;
				if (control == null)
				{
					goto IL_5E;
				}
				IL_54:
				num2 = 6;
				result = control;
				goto IL_412;
				IL_5E:
				num2 = 8;
				result = A_2.Parent;
				goto IL_412;
				IL_6C:
				num2 = 9;
				IEnumerator enumerator = A_1.Controls.GetEnumerator();
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					Control control2 = (Control)obj;
					IL_8F:
					num2 = 10;
					if (control2 != A_2 && control2 is ControlHolder)
					{
						IL_A6:
						num2 = 11;
						ControlHolder controlHolder = (ControlHolder)control2;
						IL_B2:
						num2 = 12;
						if (controlHolder.ControlType == ControlTypeEnum.Panel | controlHolder.ControlType == ControlTypeEnum.GroupBox | controlHolder.ControlType == ControlTypeEnum.Gauges | controlHolder.ControlType == ControlTypeEnum.Map)
						{
							IL_E6:
							num2 = 13;
							if (controlHolder.ChildControl.ClientRectangle.Contains(controlHolder.ChildControl.PointToClient(A_0)))
							{
								IL_110:
								num2 = 14;
								control = this.OO00_.O.(A_0, controlHolder.ChildControl, A_2, false);
								IL_125:
								num2 = 15;
								if (control != null)
								{
									IL_12C:
									num2 = 16;
									result = control;
									goto IL_412;
								}
								IL_137:
								num2 = 18;
								result = controlHolder.ChildControl;
								goto IL_412;
							}
						}
						else
						{
							IL_147:
							num2 = 20;
							if (controlHolder.ControlType == ControlTypeEnum.PictureBox)
							{
								IL_158:
								num2 = 21;
								PictureBox pictureBox = ((CustomPictureBox)controlHolder.ChildControl).PictureBox1;
								IL_16E:
								num2 = 22;
								ControlHolder controlHolder2 = null;
								IL_174:
								num2 = 23;
								Control control3 = pictureBox;
								for (;;)
								{
									IL_1A3:
									num2 = 25;
									if (control3 == null)
									{
										break;
									}
									IL_17D:
									num2 = 26;
									if (control3 is ControlHolder)
									{
										goto IL_189;
									}
									IL_197:
									num2 = 29;
									control3 = control3.Parent;
								}
								IL_1AA:
								num2 = 31;
								if (controlHolder2 == null)
								{
									goto IL_3E6;
								}
								IL_1B4:
								num2 = 33;
								if (!controlHolder2.ClientRectangle.Contains(pictureBox.PointToClient(A_0)))
								{
									goto IL_3E6;
								}
								IL_1D4:
								num2 = 34;
								control = this.OO00_.O.(A_0, pictureBox, A_2, false);
								IL_1E4:
								num2 = 35;
								if (control != null)
								{
									IL_1EB:
									num2 = 36;
									result = control;
									goto IL_412;
								}
								IL_1F6:
								num2 = 38;
								result = pictureBox;
								goto IL_412;
								IL_189:
								num2 = 27;
								controlHolder2 = (ControlHolder)control3;
								goto IL_1AA;
							}
							IL_201:
							num2 = 40;
							if (controlHolder.ControlType == ControlTypeEnum.TabControl)
							{
								IL_20F:
								num2 = 41;
								C1DockingTab c1DockingTab = (C1DockingTab)controlHolder.ChildControl;
								IL_220:
								num2 = 42;
								if (c1DockingTab.SelectedTab.ClientRectangle.Contains(c1DockingTab.SelectedTab.PointToClient(A_0)))
								{
									IL_247:
									num2 = 43;
									control = this.OO00_.O.(A_0, c1DockingTab.SelectedTab, A_2, false);
									IL_25C:
									num2 = 44;
									if (control != null)
									{
										IL_263:
										num2 = 45;
										result = control;
										goto IL_412;
									}
									IL_26E:
									num2 = 47;
									result = c1DockingTab.SelectedTab;
									goto IL_412;
								}
								else
								{
									IL_27E:
									c1DockingTab = null;
								}
							}
							else
							{
								IL_286:
								num2 = 50;
								if (controlHolder.ControlType == ControlTypeEnum.NavBar)
								{
									IL_294:
									num2 = 51;
									C1NavBar c1NavBar = (C1NavBar)controlHolder.ChildControl;
									IL_2A5:
									num2 = 52;
									if (c1NavBar.SelectedPanel.ClientRectangle.Contains(c1NavBar.SelectedPanel.PointToClient(A_0)))
									{
										IL_2CC:
										num2 = 53;
										control = this.OO00_.O.(A_0, c1NavBar.SelectedPanel, A_2, false);
										IL_2E1:
										num2 = 54;
										if (control != null)
										{
											IL_2E8:
											num2 = 55;
											result = control;
											goto IL_412;
										}
										IL_2F3:
										num2 = 57;
										result = c1NavBar.SelectedPanel;
										goto IL_412;
									}
									else
									{
										IL_303:
										c1NavBar = null;
									}
								}
								else
								{
									IL_30B:
									num2 = 60;
									if (controlHolder.ControlType == ControlTypeEnum.SplitContainer)
									{
										IL_31C:
										num2 = 61;
										OOo__0ooOOO ooo__0ooOOO = (OOo__0ooOOO)controlHolder.ChildControl;
										IL_32D:
										num2 = 62;
										if (ooo__0ooOOO.O_00oOOOo.oO0.().ClientRectangle.Contains(ooo__0ooOOO.O_00oOOOo.oO0.().PointToClient(A_0)))
										{
											IL_354:
											num2 = 63;
											control = this.OO00_.O.(A_0, ooo__0ooOOO.O_00oOOOo.oO0.(), A_2, false);
											IL_369:
											num2 = 64;
											if (control != null)
											{
												IL_370:
												num2 = 65;
												result = control;
												goto IL_412;
											}
											IL_37B:
											num2 = 67;
											result = ooo__0ooOOO.O_00oOOOo.oO0.();
											goto IL_412;
										}
										else
										{
											IL_38B:
											num2 = 68;
											if (ooo__0ooOOO.O.0_O0_.().ClientRectangle.Contains(ooo__0ooOOO.O.0_O0_.().PointToClient(A_0)))
											{
												IL_3B2:
												num2 = 69;
												control = this.OO00_.O.(A_0, ooo__0ooOOO.O.0_O0_.(), A_2, false);
												IL_3C7:
												num2 = 70;
												if (control != null)
												{
													IL_3CE:
													num2 = 71;
													result = control;
													goto IL_412;
												}
												IL_3D6:
												num2 = 73;
												result = ooo__0ooOOO.O.0_O0_.();
												goto IL_412;
											}
											else
											{
												IL_3E3:
												ooo__0ooOOO = null;
											}
										}
									}
								}
							}
						}
					}
					IL_3E6:
					num2 = 75;
				}
				IL_3F5:
				num2 = 76;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
				IL_40D:
				num2 = 77;
				result = null;
				IL_412:
				goto IL_59C;
				IL_417:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_55D:
				goto IL_591;
				IL_55F:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_56F:;
			}
			catch when (endfilter(obj2 is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj3;
				goto IL_55F;
			}
			IL_591:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_59C:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
			return result;
		}

		// Token: 0x06003A7B RID: 14971 RVA: 0x00196178 File Offset: 0x00194378
		public O000O00Oo__oO <<EMPTY_NAME>>()
		{
			Control control = (C1DockingTab)this.ChildControl;
			O000O00Oo__oO o000O00Oo__oO = new O000O00Oo__oO();
			control.Controls.Add(o000O00Oo__oO);
			o\u3002\u3002\u3002\u3002\u3000\u3002 @object = (o\u3002\u3002\u3002\u3002\u3000\u3002)base.FindForm();
			o000O00Oo__oO.Click += this.Oo_.o0_00OoO0.;
			o000O00Oo__oO.MouseDown += this.O___O__.o__0o.;
			o000O00Oo__oO.MouseDown += @object.o_.0__.;
			o000O00Oo__oO.MouseMove += @object.o_0.00000Oo_o.;
			o000O00Oo__oO.MouseUp += @object.O.OOO__o.;
			o000O00Oo__oO.AllowDrop = true;
			o000O00Oo__oO.DragEnter += @object.oO0O0_oo.0o.;
			o000O00Oo__oO.DragDrop += @object.o__o000._.;
			return o000O00Oo__oO;
		}

		// Token: 0x06003A7C RID: 14972 RVA: 0x00196238 File Offset: 0x00194438
		internal oo_0oooo0o <<EMPTY_NAME>>()
		{
			Control control = (C1NavBar)this.ChildControl;
			oo_0oooo0o oo_0oooo0o = new oo_0oooo0o();
			control.Controls.Add(oo_0oooo0o);
			o\u3002\u3002\u3002\u3002\u3000\u3002 @object = (o\u3002\u3002\u3002\u3002\u3000\u3002)base.FindForm();
			oo_0oooo0o.Click += this.Oo_.o0_00OoO0.;
			oo_0oooo0o.MouseDown += this.O___O__.o__0o.;
			oo_0oooo0o.MouseDown += @object.o_.0__.;
			oo_0oooo0o.MouseMove += @object.o_0.00000Oo_o.;
			oo_0oooo0o.MouseUp += @object.O.OOO__o.;
			oo_0oooo0o.AllowDrop = true;
			oo_0oooo0o.DragEnter += @object.oO0O0_oo.0o.;
			oo_0oooo0o.DragDrop += @object.o__o000._.;
			return oo_0oooo0o;
		}

		// Token: 0x06003A7D RID: 14973 RVA: 0x001962F8 File Offset: 0x001944F8
		private void <<EMPTY_NAME>>(object A_0, SelectedIndexChangingEventArgs A_1)
		{
			C1DockingTab c1DockingTab = (C1DockingTab)A_0;
			if (c1DockingTab.SelectedTab != null)
			{
				O_0_OoOoO.O__.0o_0.(c1DockingTab.SelectedTab.Controls);
			}
		}

		// Token: 0x06003A7E RID: 14974 RVA: 0x00196326 File Offset: 0x00194526
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (base.FindForm() != null)
			{
				PropertyGridEx2 propertyGridEx = ((O\u3000\u3002\u3000\u3000\u3000o\u3002\u3002\u3002)base.FindForm().MdiParent).Oo_.Oo_OO_0__O.();
				propertyGridEx.SelectedObjects = propertyGridEx.SelectedObjects;
			}
		}

		// Token: 0x06003A7F RID: 14975 RVA: 0x00196354 File Offset: 0x00194554
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			try
			{
				foreach (object obj in ((C1NavBar)A_0).Panels)
				{
					O_0_OoOoO.O__.0o_0.(((C1NavBarPanel)obj).Controls);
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
			if (base.FindForm() != null)
			{
				PropertyGridEx2 propertyGridEx = ((O\u3000\u3002\u3000\u3000\u3000o\u3002\u3002\u3002)base.FindForm().MdiParent).Oo_.Oo_OO_0__O.();
				propertyGridEx.SelectedObjects = propertyGridEx.SelectedObjects;
			}
		}

		// Token: 0x06003A80 RID: 14976 RVA: 0x001963E4 File Offset: 0x001945E4
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.IsFixedHeight)
			{
				base.Height = this.ChildControl.Height;
			}
			if (this.IsFixedWidth)
			{
				base.Width = this.ChildControl.Width;
			}
		}

		// Token: 0x06003A81 RID: 14977 RVA: 0x00196418 File Offset: 0x00194618
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (base.FindForm() != null && this.ChildControl is C1TextBox)
			{
				C1TextBox c1TextBox = (C1TextBox)this.ChildControl;
				if (!c1TextBox.Multiline)
				{
					base.Height = c1TextBox.PreferredHeight;
				}
			}
		}

		// Token: 0x06003A82 RID: 14978 RVA: 0x0019645C File Offset: 0x0019465C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.ChildControl is C1TextBox)
			{
				C1TextBox c1TextBox = (C1TextBox)this.ChildControl;
				if (!c1TextBox.Multiline)
				{
					base.Height = c1TextBox.PreferredHeight;
				}
				else
				{
					base.Height = c1TextBox.PreferredHeight * 5;
				}
			}
		}

		// Token: 0x06003A83 RID: 14979 RVA: 0x001964A8 File Offset: 0x001946A8
		private void <<EMPTY_NAME>>(object A_0, TreeViewEventArgs A_1)
		{
			((O\u3000\u3002\u3000\u3000\u3000o\u3002\u3002\u3002)base.FindForm().MdiParent).Oo_.Oo_OO_0__O.().Refresh();
		}

		// Token: 0x06003A84 RID: 14980 RVA: 0x001964C4 File Offset: 0x001946C4
		private void <<EMPTY_NAME>>(object A_0, NodeLabelEditEventArgs A_1)
		{
			PropertyGridEx2 propertyGridEx = ((O\u3000\u3002\u3000\u3000\u3000o\u3002\u3002\u3002)base.FindForm().MdiParent).Oo_.Oo_OO_0__O.();
			propertyGridEx.SelectedObjects = propertyGridEx.SelectedObjects;
			if (this.o._o. != null && Operators.CompareString(this.o._o..o.0_O_oO_O0O_.(), A_1.Label, true) != 0)
			{
				((o\u3002\u3002\u3002\u3002\u3000\u3002)base.FindForm()).oooOOO.o..Add(this.o._o.);
			}
			this.o._o. = null;
		}

		// Token: 0x06003A85 RID: 14981 RVA: 0x00196536 File Offset: 0x00194736
		private void <<EMPTY_NAME>>(object A_0, NodeLabelEditEventArgs A_1)
		{
			this.o._o. = new oOo_oOoO_oO_0(A_1.Node, this);
		}

		// Token: 0x06003A86 RID: 14982 RVA: 0x0019654C File Offset: 0x0019474C
		public void <<EMPTY_NAME>>()
		{
			o\u3002\u3002\u3002\u3002\u3000\u3002 o_u3002_u3002_u3002_u3002_u3000_u = (o\u3002\u3002\u3002\u3002\u3000\u3002)base.FindForm();
			if (this.ChildControl is Panel)
			{
				((Panel)this.ChildControl).AutoScrollPosition = new Point(0, 0);
			}
			if (this.ControlType == ControlTypeEnum.Table)
			{
				string text = Conversions.ToString(this.DataRow["Key"]);
				DataRow dataRow = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Find(new object[]
				{
					text,
					oooOo.o00O__.O_00O.
				});
				if (dataRow != null)
				{
					dataRow["Config"] = "";
				}
			}
			this.DataRow["Property"] = O__OO0__O.O.__.(o_u3002_u3002_u3002_u3002_u3000_u.O._0oO_O0__o.[this.Key], false, '\v', false);
			string text2 = O__OO0__O.O.__.(o_u3002_u3002_u3002_u3002_u3000_u.O._0oO_O0__o.[this.Key], true, '\v', false);
			if (Operators.CompareString(text2, "", true) > 0)
			{
				this.DataRow["Code"] = o__Oo__OOO0_.o__0__.o0o0O_.(text2, o0oO0O0_0__.o0.oO_oo_o.(), o0oO0O0_0__.o0.oO_oo_o.());
			}
			else
			{
				this.DataRow["Code"] = null;
			}
			if (this.ControlType == ControlTypeEnum.Panel | this.ControlType == ControlTypeEnum.GroupBox | this.ControlType == ControlTypeEnum.Gauges | this.ControlType == ControlTypeEnum.Map)
			{
				try
				{
					foreach (object obj in this.ChildControl.Controls)
					{
						Control control = (Control)obj;
						if (control is ControlHolder)
						{
							((ControlHolder)control).o.OOoO0.();
						}
					}
					return;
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
			if (this.ControlType == ControlTypeEnum.PictureBox)
			{
				try
				{
					foreach (object obj2 in ((CustomPictureBox)this.ChildControl).PictureBox1.Controls)
					{
						Control control = (Control)obj2;
						if (control is ControlHolder)
						{
							((ControlHolder)control).o.OOoO0.();
						}
					}
					return;
				}
				finally
				{
					IEnumerator enumerator2;
					if (enumerator2 is IDisposable)
					{
						(enumerator2 as IDisposable).Dispose();
					}
				}
			}
			if (this.ControlType == ControlTypeEnum.TabControl)
			{
				C1DockingTab c1DockingTab = (C1DockingTab)this.ChildControl;
				try
				{
					foreach (object obj3 in c1DockingTab.TabPages)
					{
						O000O00Oo__oO o000O00Oo__oO = (O000O00Oo__oO)obj3;
						try
						{
							foreach (object obj4 in o000O00Oo__oO.Controls)
							{
								Control control = (Control)obj4;
								if (control is ControlHolder)
								{
									((ControlHolder)control).o.OOoO0.();
									((ControlHolder)control).DataRow["Page"] = c1DockingTab.TabPages.IndexOf(o000O00Oo__oO);
								}
							}
						}
						finally
						{
							IEnumerator enumerator4;
							if (enumerator4 is IDisposable)
							{
								(enumerator4 as IDisposable).Dispose();
							}
						}
					}
				}
				finally
				{
					IEnumerator enumerator3;
					if (enumerator3 is IDisposable)
					{
						(enumerator3 as IDisposable).Dispose();
					}
				}
				c1DockingTab = null;
			}
			else if (this.ControlType == ControlTypeEnum.NavBar)
			{
				C1NavBar c1NavBar = (C1NavBar)this.ChildControl;
				try
				{
					foreach (object obj5 in c1NavBar.Panels)
					{
						oo_0oooo0o oo_0oooo0o = (oo_0oooo0o)obj5;
						try
						{
							foreach (object obj6 in oo_0oooo0o.Controls)
							{
								Control control = (Control)obj6;
								if (control is ControlHolder)
								{
									((ControlHolder)control).o.OOoO0.();
									((ControlHolder)control).DataRow["Page"] = c1NavBar.Panels.IndexOf(oo_0oooo0o);
								}
							}
						}
						finally
						{
							IEnumerator enumerator6;
							if (enumerator6 is IDisposable)
							{
								(enumerator6 as IDisposable).Dispose();
							}
						}
					}
				}
				finally
				{
					IEnumerator enumerator5;
					if (enumerator5 is IDisposable)
					{
						(enumerator5 as IDisposable).Dispose();
					}
				}
				c1NavBar = null;
			}
			else if (this.ControlType == ControlTypeEnum.SplitContainer)
			{
				OOo__0ooOOO ooo__0ooOOO = (OOo__0ooOOO)this.ChildControl;
				try
				{
					foreach (object obj7 in ooo__0ooOOO.O_00oOOOo.oO0.().Controls)
					{
						Control control = (Control)obj7;
						if (control is ControlHolder)
						{
							((ControlHolder)control).o.OOoO0.();
							((ControlHolder)control).DataRow["Page"] = 1;
						}
					}
				}
				finally
				{
					IEnumerator enumerator7;
					if (enumerator7 is IDisposable)
					{
						(enumerator7 as IDisposable).Dispose();
					}
				}
				try
				{
					foreach (object obj8 in ooo__0ooOOO.O.0_O0_.().Controls)
					{
						Control control = (Control)obj8;
						if (control is ControlHolder)
						{
							((ControlHolder)control).o.OOoO0.();
							((ControlHolder)control).DataRow["Page"] = 2;
						}
					}
				}
				finally
				{
					IEnumerator enumerator8;
					if (enumerator8 is IDisposable)
					{
						(enumerator8 as IDisposable).Dispose();
					}
				}
				ooo__0ooOOO = null;
			}
		}

		// Token: 0x06003A87 RID: 14983 RVA: 0x00196A94 File Offset: 0x00194C94
		public DataRow <<EMPTY_NAME>>(DataTable A_0)
		{
			int num;
			DataRow result;
			int num5;
			object obj9;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				DataRow dataRow = A_0.NewRow();
				IL_11:
				num2 = 3;
				dataRow.ItemArray = this.DataRow.ItemArray;
				IL_25:
				num2 = 4;
				A_0.Rows.Add(dataRow);
				IL_34:
				num2 = 5;
				o\u3002\u3002\u3002\u3002\u3000\u3002 o_u3002_u3002_u3002_u3002_u3000_u = (o\u3002\u3002\u3002\u3002\u3000\u3002)base.FindForm();
				IL_43:
				num2 = 6;
				dataRow["Property"] = O__OO0__O.O.__.(o_u3002_u3002_u3002_u3002_u3000_u.O._0oO_O0__o.[this.Key], false, '\v', false);
				IL_6C:
				num2 = 7;
				string a_ = O__OO0__O.O.__.(o_u3002_u3002_u3002_u3002_u3000_u.O._0oO_O0__o.[this.Key], true, '\v', false);
				IL_8B:
				num2 = 8;
				dataRow["Code"] = o__Oo__OOO0_.o__0__.o0o0O_.(a_, o0oO0O0_0__.o0.oO_oo_o.(), o0oO0O0_0__.o0.oO_oo_o.());
				IL_AA:
				num2 = 9;
				if (!(this.ControlType == ControlTypeEnum.Panel | this.ControlType == ControlTypeEnum.GroupBox | this.ControlType == ControlTypeEnum.Gauges | this.ControlType == ControlTypeEnum.Map))
				{
					goto IL_148;
				}
				IL_DA:
				num2 = 10;
				IEnumerator enumerator = this.ChildControl.Controls.GetEnumerator();
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					Control control = (Control)obj;
					IL_FF:
					num2 = 11;
					if (control is ControlHolder)
					{
						IL_10B:
						num2 = 12;
						((ControlHolder)control).O.0_oo.(A_0);
					}
					IL_11C:
					num2 = 13;
				}
				IL_128:
				num2 = 14;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
					goto IL_4E1;
				}
				goto IL_4E1;
				IL_148:
				num2 = 16;
				if (this.ControlType != ControlTypeEnum.PictureBox)
				{
					goto IL_1CD;
				}
				IL_155:
				num2 = 17;
				IEnumerator enumerator2 = ((CustomPictureBox)this.ChildControl).PictureBox1.Controls.GetEnumerator();
				while (enumerator2.MoveNext())
				{
					object obj2 = enumerator2.Current;
					Control control = (Control)obj2;
					IL_184:
					num2 = 18;
					if (control is ControlHolder)
					{
						IL_190:
						num2 = 19;
						((ControlHolder)control).O.0_oo.(A_0);
					}
					IL_1A1:
					num2 = 20;
				}
				IL_1AD:
				num2 = 21;
				if (enumerator2 is IDisposable)
				{
					(enumerator2 as IDisposable).Dispose();
					goto IL_4E1;
				}
				goto IL_4E1;
				IL_1CD:
				num2 = 23;
				if (this.ControlType != ControlTypeEnum.TabControl)
				{
					goto IL_2CC;
				}
				IL_1DD:
				num2 = 24;
				C1DockingTab c1DockingTab = (C1DockingTab)this.ChildControl;
				IL_1ED:
				num2 = 25;
				IEnumerator enumerator3 = c1DockingTab.TabPages.GetEnumerator();
				while (enumerator3.MoveNext())
				{
					object obj3 = enumerator3.Current;
					O000O00Oo__oO o000O00Oo__oO = (O000O00Oo__oO)obj3;
					IL_211:
					num2 = 26;
					IEnumerator enumerator4 = o000O00Oo__oO.Controls.GetEnumerator();
					while (enumerator4.MoveNext())
					{
						object obj4 = enumerator4.Current;
						Control control = (Control)obj4;
						IL_232:
						num2 = 27;
						if (control is ControlHolder)
						{
							IL_23E:
							num2 = 28;
							int num3 = c1DockingTab.TabPages.IndexOf(o000O00Oo__oO);
							IL_251:
							num2 = 29;
							DataRow dataRow2 = ((ControlHolder)control).O.0_oo.(A_0);
							IL_263:
							num2 = 30;
							dataRow2["Page"] = num3;
						}
						IL_279:
						num2 = 31;
					}
					IL_285:
					num2 = 32;
					if (enumerator4 is IDisposable)
					{
						(enumerator4 as IDisposable).Dispose();
					}
					IL_29D:
					num2 = 33;
				}
				IL_2AC:
				num2 = 34;
				if (enumerator3 is IDisposable)
				{
					(enumerator3 as IDisposable).Dispose();
				}
				IL_2C4:
				c1DockingTab = null;
				goto IL_4E1;
				IL_2CC:
				num2 = 37;
				if (this.ControlType != ControlTypeEnum.NavBar)
				{
					goto IL_3C4;
				}
				IL_2DC:
				num2 = 38;
				C1NavBar c1NavBar = (C1NavBar)this.ChildControl;
				IL_2EC:
				num2 = 39;
				IEnumerator enumerator5 = c1NavBar.Panels.GetEnumerator();
				while (enumerator5.MoveNext())
				{
					object obj5 = enumerator5.Current;
					oo_0oooo0o oo_0oooo0o = (oo_0oooo0o)obj5;
					IL_310:
					num2 = 40;
					IEnumerator enumerator6 = oo_0oooo0o.Controls.GetEnumerator();
					while (enumerator6.MoveNext())
					{
						object obj6 = enumerator6.Current;
						Control control = (Control)obj6;
						IL_331:
						num2 = 41;
						if (control is ControlHolder)
						{
							IL_33D:
							num2 = 42;
							DataRow dataRow2 = ((ControlHolder)control).O.0_oo.(A_0);
							IL_34F:
							num2 = 43;
							dataRow2["Page"] = c1NavBar.Panels.IndexOf(oo_0oooo0o);
						}
						IL_371:
						num2 = 44;
					}
					IL_37D:
					num2 = 45;
					if (enumerator6 is IDisposable)
					{
						(enumerator6 as IDisposable).Dispose();
					}
					IL_395:
					num2 = 46;
				}
				IL_3A4:
				num2 = 47;
				if (enumerator5 is IDisposable)
				{
					(enumerator5 as IDisposable).Dispose();
				}
				IL_3BC:
				c1NavBar = null;
				goto IL_4E1;
				IL_3C4:
				num2 = 50;
				if (this.ControlType != ControlTypeEnum.SplitContainer)
				{
					goto IL_4E1;
				}
				IL_3D4:
				num2 = 51;
				OOo__0ooOOO ooo__0ooOOO = (OOo__0ooOOO)this.ChildControl;
				IL_3E4:
				num2 = 52;
				IEnumerator enumerator7 = ooo__0ooOOO.O_00oOOOo.oO0.().Controls.GetEnumerator();
				while (enumerator7.MoveNext())
				{
					object obj7 = enumerator7.Current;
					Control control = (Control)obj7;
					IL_40A:
					num2 = 53;
					if (control is ControlHolder)
					{
						IL_416:
						num2 = 54;
						DataRow dataRow2 = ((ControlHolder)control).O.0_oo.(A_0);
						IL_428:
						num2 = 55;
						dataRow2["Page"] = 1;
					}
					IL_43D:
					num2 = 56;
				}
				IL_449:
				num2 = 57;
				if (enumerator7 is IDisposable)
				{
					(enumerator7 as IDisposable).Dispose();
				}
				IL_461:
				num2 = 58;
				IEnumerator enumerator8 = ooo__0ooOOO.O.0_O0_.().Controls.GetEnumerator();
				while (enumerator8.MoveNext())
				{
					object obj8 = enumerator8.Current;
					Control control = (Control)obj8;
					IL_487:
					num2 = 59;
					if (control is ControlHolder)
					{
						IL_493:
						num2 = 60;
						DataRow dataRow2 = ((ControlHolder)control).O.0_oo.(A_0);
						IL_4A5:
						num2 = 61;
						dataRow2["Page"] = 2;
					}
					IL_4BA:
					num2 = 62;
				}
				IL_4C6:
				num2 = 63;
				if (enumerator8 is IDisposable)
				{
					(enumerator8 as IDisposable).Dispose();
				}
				IL_4DE:
				ooo__0ooOOO = null;
				IL_4E1:
				o_u3002_u3002_u3002_u3002_u3000_u = null;
				IL_4E4:
				num2 = 66;
				result = dataRow;
				IL_4EA:
				goto IL_648;
				IL_4EF:
				int num4 = num5 + 1;
				num5 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num4);
				IL_609:
				goto IL_63D;
				IL_60B:
				num5 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_61B:;
			}
			catch when (endfilter(obj9 is Exception & num != 0 & num5 == 0))
			{
				Exception ex = (Exception)obj10;
				goto IL_60B;
			}
			IL_63D:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_648:
			if (num5 != 0)
			{
				ProjectData.ClearProjectError();
			}
			return result;
		}

		// Token: 0x06003A88 RID: 14984 RVA: 0x00197110 File Offset: 0x00195310
		public void <<EMPTY_NAME>>(object A_0, SplitterCancelEventArgs A_1)
		{
			if (this.oo0___0oOo0.o. == null)
			{
				this.oo0___0oOo0.o. = new o00O000O(this);
			}
		}

		// Token: 0x06003A89 RID: 14985 RVA: 0x00197126 File Offset: 0x00195326
		public void <<EMPTY_NAME>>(object A_0, SplitterEventArgs A_1)
		{
			if (this.oo0___0oOo0.o. != null)
			{
				((o\u3002\u3002\u3002\u3002\u3000\u3002)base.FindForm()).oooOOO.o..Add(this.oo0___0oOo0.o.);
				this.oo0___0oOo0.o. = null;
			}
		}

		// Token: 0x17000CDC RID: 3292
		// (get) Token: 0x06003A8A RID: 14986 RVA: 0x00197152 File Offset: 0x00195352
		// (set) Token: 0x06003A8B RID: 14987 RVA: 0x0019715A File Offset: 0x0019535A
		public string DynamicKey
		{
			get
			{
				return this.OOo_o_0oO.o.;
			}
			set
			{
				this.OOo_o_0oO.o. = value;
			}
		}

		// Token: 0x06003A8C RID: 14988 RVA: 0x00197164 File Offset: 0x00195364
		private void <<EMPTY_NAME>>(object A_0, PaintEventArgs A_1)
		{
			if (this.ControlType == ControlTypeEnum.Line)
			{
				if (!this.Selected)
				{
					try
					{
						base.Region = this.ChildControl.Region;
						return;
					}
					catch (Exception ex)
					{
						return;
					}
				}
				base.Region = null;
			}
		}

		// Token: 0x04001821 RID: 6177
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04001822 RID: 6178
		[CompilerGenerated]
		[AccessedThroughProperty("FocusLabel")]
		private TextBox <<EMPTY_NAME>>;

		// Token: 0x04001823 RID: 6179
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001824 RID: 6180
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001825 RID: 6181
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001826 RID: 6182
		private string <<EMPTY_NAME>>;

		// Token: 0x04001827 RID: 6183
		private DataRow <<EMPTY_NAME>>;

		// Token: 0x04001828 RID: 6184
		private string <<EMPTY_NAME>>;

		// Token: 0x04001829 RID: 6185
		[CompilerGenerated]
		private ControlHolder.O0oooO_ <<EMPTY_NAME>>;

		// Token: 0x0400182A RID: 6186
		[CompilerGenerated]
		private ControlHolder.ooooo_o_oo <<EMPTY_NAME>>;

		// Token: 0x0400182B RID: 6187
		[CompilerGenerated]
		private ControlHolder.OOo_0oOO <<EMPTY_NAME>>;

		// Token: 0x0400182C RID: 6188
		[CompilerGenerated]
		private ControlHolder.o0oo_OO <<EMPTY_NAME>>;

		// Token: 0x0400182D RID: 6189
		internal oo0Oo0Oo <<EMPTY_NAME>>;

		// Token: 0x0400182E RID: 6190
		private Point <<EMPTY_NAME>>;

		// Token: 0x0400182F RID: 6191
		private Point <<EMPTY_NAME>>;

		// Token: 0x04001830 RID: 6192
		private Control <<EMPTY_NAME>>;

		// Token: 0x04001831 RID: 6193
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001832 RID: 6194
		private Control <<EMPTY_NAME>>;

		// Token: 0x04001833 RID: 6195
		private ControlTypeEnum <<EMPTY_NAME>>;

		// Token: 0x04001834 RID: 6196
		private O00 <<EMPTY_NAME>>;

		// Token: 0x04001835 RID: 6197
		private o00O000O <<EMPTY_NAME>>;

		// Token: 0x04001836 RID: 6198
		private oOo_oOoO_oO_0 <<EMPTY_NAME>>;

		// Token: 0x04001837 RID: 6199
		private Point <<EMPTY_NAME>>;

		// Token: 0x04001838 RID: 6200
		private int a;

		// Token: 0x0200038E RID: 910
		// (Invoke) Token: 0x06003A90 RID: 14992
		public delegate void O0oooO_(ControlHolder A_0);

		// Token: 0x0200038F RID: 911
		// (Invoke) Token: 0x06003A94 RID: 14996
		public delegate void ooooo_o_oo(ControlHolder A_0);

		// Token: 0x02000390 RID: 912
		// (Invoke) Token: 0x06003A98 RID: 15000
		public delegate void OOo_0oOO(ControlHolder A_0);

		// Token: 0x02000391 RID: 913
		// (Invoke) Token: 0x06003A9C RID: 15004
		public delegate void o0oo_OO(ControlHolder A_0);
	}
}
