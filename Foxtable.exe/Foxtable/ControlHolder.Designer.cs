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
	// Token: 0x0200039D RID: 925
	[DesignerGenerated]
	internal class ControlHolder : UserControl
	{
		// Token: 0x06003CBE RID: 15550 RVA: 0x001B94D3 File Offset: 0x001B76D3
		[DebuggerNonUserCode]
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.o._o. != null)
			{
				this.o._o..Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06003CBF RID: 15551 RVA: 0x001B94F4 File Offset: 0x001B76F4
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

		// Token: 0x06003CC0 RID: 15552 RVA: 0x001B95D4 File Offset: 0x001B77D4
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

		// Token: 0x17000CD4 RID: 3284
		// (get) Token: 0x06003CC1 RID: 15553 RVA: 0x001B9646 File Offset: 0x001B7846
		// (set) Token: 0x06003CC2 RID: 15554 RVA: 0x001B964E File Offset: 0x001B784E
		internal virtual TextBox FocusLabel { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1400000D RID: 13
		// (add) Token: 0x06003CC3 RID: 15555 RVA: 0x001B9658 File Offset: 0x001B7858
		// (remove) Token: 0x06003CC4 RID: 15556 RVA: 0x001B9690 File Offset: 0x001B7890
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
		// (add) Token: 0x06003CC5 RID: 15557 RVA: 0x001B96C8 File Offset: 0x001B78C8
		// (remove) Token: 0x06003CC6 RID: 15558 RVA: 0x001B9700 File Offset: 0x001B7900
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
		// (add) Token: 0x06003CC7 RID: 15559 RVA: 0x001B9738 File Offset: 0x001B7938
		// (remove) Token: 0x06003CC8 RID: 15560 RVA: 0x001B9770 File Offset: 0x001B7970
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
		// (add) Token: 0x06003CC9 RID: 15561 RVA: 0x001B97A8 File Offset: 0x001B79A8
		// (remove) Token: 0x06003CCA RID: 15562 RVA: 0x001B97E0 File Offset: 0x001B79E0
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

		// Token: 0x06003CCB RID: 15563 RVA: 0x001B9818 File Offset: 0x001B7A18
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			ControlHolder.o0oo_OO o0oo_OO = this.o._o.;
			if (o0oo_OO != null)
			{
				o0oo_OO(this);
			}
		}

		// Token: 0x17000CD5 RID: 3285
		// (get) Token: 0x06003CCC RID: 15564 RVA: 0x001B9836 File Offset: 0x001B7A36
		[Browsable(false)]
		public string DisplayName
		{
			get
			{
				return base.Name;
			}
		}

		// Token: 0x06003CCD RID: 15565 RVA: 0x001B9840 File Offset: 0x001B7A40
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

		// Token: 0x17000CD6 RID: 3286
		// (get) Token: 0x06003CCE RID: 15566 RVA: 0x001B9923 File Offset: 0x001B7B23
		// (set) Token: 0x06003CCF RID: 15567 RVA: 0x001B992B File Offset: 0x001B7B2B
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

		// Token: 0x17000CD7 RID: 3287
		// (get) Token: 0x06003CD0 RID: 15568 RVA: 0x001B9934 File Offset: 0x001B7B34
		// (set) Token: 0x06003CD1 RID: 15569 RVA: 0x001B993C File Offset: 0x001B7B3C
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

		// Token: 0x17000CD8 RID: 3288
		// (get) Token: 0x06003CD2 RID: 15570 RVA: 0x001B9945 File Offset: 0x001B7B45
		// (set) Token: 0x06003CD3 RID: 15571 RVA: 0x001B9950 File Offset: 0x001B7B50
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

		// Token: 0x17000CD9 RID: 3289
		// (get) Token: 0x06003CD4 RID: 15572 RVA: 0x001B99A1 File Offset: 0x001B7BA1
		// (set) Token: 0x06003CD5 RID: 15573 RVA: 0x001B99AC File Offset: 0x001B7BAC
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

		// Token: 0x17000CDA RID: 3290
		// (get) Token: 0x06003CD6 RID: 15574 RVA: 0x001B9B64 File Offset: 0x001B7D64
		// (set) Token: 0x06003CD7 RID: 15575 RVA: 0x001B9B6C File Offset: 0x001B7D6C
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

		// Token: 0x17000CDB RID: 3291
		// (get) Token: 0x06003CD8 RID: 15576 RVA: 0x001B9B91 File Offset: 0x001B7D91
		// (set) Token: 0x06003CD9 RID: 15577 RVA: 0x001B9B99 File Offset: 0x001B7D99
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

		// Token: 0x17000CDC RID: 3292
		// (get) Token: 0x06003CDA RID: 15578 RVA: 0x001B9BA4 File Offset: 0x001B7DA4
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

		// Token: 0x17000CDD RID: 3293
		// (get) Token: 0x06003CDB RID: 15579 RVA: 0x001B9C09 File Offset: 0x001B7E09
		// (set) Token: 0x06003CDC RID: 15580 RVA: 0x001B9C14 File Offset: 0x001B7E14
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

		// Token: 0x17000CDE RID: 3294
		// (get) Token: 0x06003CDD RID: 15581 RVA: 0x001BA190 File Offset: 0x001B8390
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

		// Token: 0x17000CDF RID: 3295
		// (get) Token: 0x06003CDE RID: 15582 RVA: 0x001BA220 File Offset: 0x001B8420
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

		// Token: 0x17000CE0 RID: 3296
		// (get) Token: 0x06003CDF RID: 15583 RVA: 0x001BA308 File Offset: 0x001B8508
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

		// Token: 0x06003CE0 RID: 15584 RVA: 0x001BA40C File Offset: 0x001B860C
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
				if (this.Oo0Ooo00.0__. == 1)
				{
					goto IL_5A8;
				}
				IL_8F:
				num2 = 12;
				this.Oo0Ooo00.0__. = 1;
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

		// Token: 0x06003CE1 RID: 15585 RVA: 0x001BAB6C File Offset: 0x001B8D6C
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

		// Token: 0x06003CE2 RID: 15586 RVA: 0x001BABCC File Offset: 0x001B8DCC
		public void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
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
				if (base.FindForm() == null)
				{
					goto IL_2D;
				}
				IL_11:
				num2 = 3;
				base.FindForm().Focus();
				IL_1F:
				num2 = 4;
				this.FocusLabel.Focus();
				IL_2D:
				num2 = 5;
				if ((DateTime.Now - this.Oo0Ooo00.0__.).TotalSeconds >= 0.5)
				{
					goto IL_18B;
				}
				IL_55:
				num2 = 6;
				if (this.ControlType != ControlTypeEnum.Button)
				{
					goto IL_18B;
				}
				IL_63:
				num2 = 7;
				o\u3002\u3000\u3002\u3000\u3002\u3000 o_u3002_u3000_u3002_u3000_u3002_u = new o\u3002\u3000\u3002\u3000\u3002\u3000("Control", "Click", "WinForm.Button");
				IL_7B:
				num2 = 8;
				ControlPropertyBase controlPropertyBase = (ControlPropertyBase)((Oo0000O_oO0)((o\u3002\u3002\u3002\u3002\u3000\u3002)base.FindForm()).O._0oO_O0__o.[this.Key]).oOo0.0_O_oo_.();
				IL_A9:
				num2 = 9;
				o_u3002_u3000_u3002_u3000_u3002_u.OO0_.0O_oo.().ooOo_oO0Oo.O.("0732");
				IL_BD:
				num2 = 10;
				if (controlPropertyBase.Click == null || controlPropertyBase.Click.Count <= 0)
				{
					goto IL_EF;
				}
				IL_D8:
				num2 = 11;
				o_u3002_u3000_u3002_u3000_u3002_u.ooO.0_Oo.(controlPropertyBase.Click[0]);
				IL_EF:
				num2 = 12;
				if (o_u3002_u3000_u3002_u3000_u3002_u.ShowDialog() != DialogResult.OK)
				{
					goto IL_181;
				}
				IL_FF:
				num2 = 13;
				if (Operators.CompareString(o_u3002_u3000_u3002_u3000_u3002_u.OO0_.0O_oo.(), "", true) != 0)
				{
					goto IL_123;
				}
				IL_116:
				num2 = 14;
				controlPropertyBase.Click = null;
				goto IL_14B;
				IL_123:
				num2 = 16;
				EventString eventString = new EventString();
				IL_12D:
				num2 = 17;
				eventString.Add(o_u3002_u3000_u3002_u3000_u3002_u.OO0_.0O_oo.());
				IL_13F:
				num2 = 18;
				controlPropertyBase.Click = eventString;
				IL_14B:
				num2 = 19;
				((O\u3000\u3002\u3000\u3000\u3000o\u3002\u3002\u3002)base.FindForm().MdiParent).Oo_.Oo_OO_0__O.().Refresh();
				IL_168:
				num2 = 20;
				((O\u3000\u3002\u3000\u3000\u3000o\u3002\u3002\u3002)base.FindForm().MdiParent).O0._0_. = true;
				IL_181:
				num2 = 21;
				o_u3002_u3000_u3002_u3000_u3002_u.Dispose();
				IL_18B:
				num2 = 22;
				this.Oo0Ooo00.0__. = DateTime.Now;
				IL_199:
				goto IL_247;
				IL_19E:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_208:
				goto IL_23C;
				IL_20A:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_21A:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_20A;
			}
			IL_23C:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_247:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06003CE3 RID: 15587 RVA: 0x001BAE44 File Offset: 0x001B9044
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

		// Token: 0x06003CE4 RID: 15588 RVA: 0x001BB0A0 File Offset: 0x001B92A0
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

		// Token: 0x06003CE5 RID: 15589 RVA: 0x001BB3B4 File Offset: 0x001B95B4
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

		// Token: 0x06003CE6 RID: 15590 RVA: 0x001BB434 File Offset: 0x001B9634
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

		// Token: 0x06003CE7 RID: 15591 RVA: 0x001BB54C File Offset: 0x001B974C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.FocusLabel.Focus();
		}

		// Token: 0x06003CE8 RID: 15592 RVA: 0x001BB55C File Offset: 0x001B975C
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

		// Token: 0x06003CE9 RID: 15593 RVA: 0x001BBB2C File Offset: 0x001B9D2C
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

		// Token: 0x06003CEA RID: 15594 RVA: 0x001BBBEC File Offset: 0x001B9DEC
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

		// Token: 0x06003CEB RID: 15595 RVA: 0x001BBCAC File Offset: 0x001B9EAC
		private void <<EMPTY_NAME>>(object A_0, SelectedIndexChangingEventArgs A_1)
		{
			C1DockingTab c1DockingTab = (C1DockingTab)A_0;
			if (c1DockingTab.SelectedTab != null)
			{
				O_0_OoOoO.O__.0o_0.(c1DockingTab.SelectedTab.Controls);
			}
		}

		// Token: 0x06003CEC RID: 15596 RVA: 0x001BBCDA File Offset: 0x001B9EDA
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (base.FindForm() != null)
			{
				PropertyGridEx2 propertyGridEx = ((O\u3000\u3002\u3000\u3000\u3000o\u3002\u3002\u3002)base.FindForm().MdiParent).Oo_.Oo_OO_0__O.();
				propertyGridEx.SelectedObjects = propertyGridEx.SelectedObjects;
			}
		}

		// Token: 0x06003CED RID: 15597 RVA: 0x001BBD08 File Offset: 0x001B9F08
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

		// Token: 0x06003CEE RID: 15598 RVA: 0x001BBD98 File Offset: 0x001B9F98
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

		// Token: 0x06003CEF RID: 15599 RVA: 0x001BBDCC File Offset: 0x001B9FCC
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

		// Token: 0x06003CF0 RID: 15600 RVA: 0x001BBE10 File Offset: 0x001BA010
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

		// Token: 0x06003CF1 RID: 15601 RVA: 0x001BBE5C File Offset: 0x001BA05C
		private void <<EMPTY_NAME>>(object A_0, TreeViewEventArgs A_1)
		{
			((O\u3000\u3002\u3000\u3000\u3000o\u3002\u3002\u3002)base.FindForm().MdiParent).Oo_.Oo_OO_0__O.().Refresh();
		}

		// Token: 0x06003CF2 RID: 15602 RVA: 0x001BBE78 File Offset: 0x001BA078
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

		// Token: 0x06003CF3 RID: 15603 RVA: 0x001BBEEA File Offset: 0x001BA0EA
		private void <<EMPTY_NAME>>(object A_0, NodeLabelEditEventArgs A_1)
		{
			this.o._o. = new oOo_oOoO_oO_0(A_1.Node, this);
		}

		// Token: 0x06003CF4 RID: 15604 RVA: 0x001BBF00 File Offset: 0x001BA100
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
				this.DataRow["Code"] = "{" + o__Oo__OOO0_.o__0__.o0o0O_.(text2, o0oO0O0_0__.o0.oO_oo_o.(), OooOOoOOo.OoO___._O0.()) + "}";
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

		// Token: 0x06003CF5 RID: 15605 RVA: 0x001BC458 File Offset: 0x001BA658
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
				dataRow["Code"] = "{" + o__Oo__OOO0_.o__0__.o0o0O_.(a_, o0oO0O0_0__.o0.oO_oo_o.(), OooOOoOOo.OoO___._O0.()) + "}";
				IL_B9:
				num2 = 9;
				if (!(this.ControlType == ControlTypeEnum.Panel | this.ControlType == ControlTypeEnum.GroupBox | this.ControlType == ControlTypeEnum.Gauges | this.ControlType == ControlTypeEnum.Map))
				{
					goto IL_157;
				}
				IL_E9:
				num2 = 10;
				IEnumerator enumerator = this.ChildControl.Controls.GetEnumerator();
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					Control control = (Control)obj;
					IL_10E:
					num2 = 11;
					if (control is ControlHolder)
					{
						IL_11A:
						num2 = 12;
						((ControlHolder)control).O.0_oo.(A_0);
					}
					IL_12B:
					num2 = 13;
				}
				IL_137:
				num2 = 14;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
					goto IL_4F0;
				}
				goto IL_4F0;
				IL_157:
				num2 = 16;
				if (this.ControlType != ControlTypeEnum.PictureBox)
				{
					goto IL_1DC;
				}
				IL_164:
				num2 = 17;
				IEnumerator enumerator2 = ((CustomPictureBox)this.ChildControl).PictureBox1.Controls.GetEnumerator();
				while (enumerator2.MoveNext())
				{
					object obj2 = enumerator2.Current;
					Control control = (Control)obj2;
					IL_193:
					num2 = 18;
					if (control is ControlHolder)
					{
						IL_19F:
						num2 = 19;
						((ControlHolder)control).O.0_oo.(A_0);
					}
					IL_1B0:
					num2 = 20;
				}
				IL_1BC:
				num2 = 21;
				if (enumerator2 is IDisposable)
				{
					(enumerator2 as IDisposable).Dispose();
					goto IL_4F0;
				}
				goto IL_4F0;
				IL_1DC:
				num2 = 23;
				if (this.ControlType != ControlTypeEnum.TabControl)
				{
					goto IL_2DB;
				}
				IL_1EC:
				num2 = 24;
				C1DockingTab c1DockingTab = (C1DockingTab)this.ChildControl;
				IL_1FC:
				num2 = 25;
				IEnumerator enumerator3 = c1DockingTab.TabPages.GetEnumerator();
				while (enumerator3.MoveNext())
				{
					object obj3 = enumerator3.Current;
					O000O00Oo__oO o000O00Oo__oO = (O000O00Oo__oO)obj3;
					IL_220:
					num2 = 26;
					IEnumerator enumerator4 = o000O00Oo__oO.Controls.GetEnumerator();
					while (enumerator4.MoveNext())
					{
						object obj4 = enumerator4.Current;
						Control control = (Control)obj4;
						IL_241:
						num2 = 27;
						if (control is ControlHolder)
						{
							IL_24D:
							num2 = 28;
							int num3 = c1DockingTab.TabPages.IndexOf(o000O00Oo__oO);
							IL_260:
							num2 = 29;
							DataRow dataRow2 = ((ControlHolder)control).O.0_oo.(A_0);
							IL_272:
							num2 = 30;
							dataRow2["Page"] = num3;
						}
						IL_288:
						num2 = 31;
					}
					IL_294:
					num2 = 32;
					if (enumerator4 is IDisposable)
					{
						(enumerator4 as IDisposable).Dispose();
					}
					IL_2AC:
					num2 = 33;
				}
				IL_2BB:
				num2 = 34;
				if (enumerator3 is IDisposable)
				{
					(enumerator3 as IDisposable).Dispose();
				}
				IL_2D3:
				c1DockingTab = null;
				goto IL_4F0;
				IL_2DB:
				num2 = 37;
				if (this.ControlType != ControlTypeEnum.NavBar)
				{
					goto IL_3D3;
				}
				IL_2EB:
				num2 = 38;
				C1NavBar c1NavBar = (C1NavBar)this.ChildControl;
				IL_2FB:
				num2 = 39;
				IEnumerator enumerator5 = c1NavBar.Panels.GetEnumerator();
				while (enumerator5.MoveNext())
				{
					object obj5 = enumerator5.Current;
					oo_0oooo0o oo_0oooo0o = (oo_0oooo0o)obj5;
					IL_31F:
					num2 = 40;
					IEnumerator enumerator6 = oo_0oooo0o.Controls.GetEnumerator();
					while (enumerator6.MoveNext())
					{
						object obj6 = enumerator6.Current;
						Control control = (Control)obj6;
						IL_340:
						num2 = 41;
						if (control is ControlHolder)
						{
							IL_34C:
							num2 = 42;
							DataRow dataRow2 = ((ControlHolder)control).O.0_oo.(A_0);
							IL_35E:
							num2 = 43;
							dataRow2["Page"] = c1NavBar.Panels.IndexOf(oo_0oooo0o);
						}
						IL_380:
						num2 = 44;
					}
					IL_38C:
					num2 = 45;
					if (enumerator6 is IDisposable)
					{
						(enumerator6 as IDisposable).Dispose();
					}
					IL_3A4:
					num2 = 46;
				}
				IL_3B3:
				num2 = 47;
				if (enumerator5 is IDisposable)
				{
					(enumerator5 as IDisposable).Dispose();
				}
				IL_3CB:
				c1NavBar = null;
				goto IL_4F0;
				IL_3D3:
				num2 = 50;
				if (this.ControlType != ControlTypeEnum.SplitContainer)
				{
					goto IL_4F0;
				}
				IL_3E3:
				num2 = 51;
				OOo__0ooOOO ooo__0ooOOO = (OOo__0ooOOO)this.ChildControl;
				IL_3F3:
				num2 = 52;
				IEnumerator enumerator7 = ooo__0ooOOO.O_00oOOOo.oO0.().Controls.GetEnumerator();
				while (enumerator7.MoveNext())
				{
					object obj7 = enumerator7.Current;
					Control control = (Control)obj7;
					IL_419:
					num2 = 53;
					if (control is ControlHolder)
					{
						IL_425:
						num2 = 54;
						DataRow dataRow2 = ((ControlHolder)control).O.0_oo.(A_0);
						IL_437:
						num2 = 55;
						dataRow2["Page"] = 1;
					}
					IL_44C:
					num2 = 56;
				}
				IL_458:
				num2 = 57;
				if (enumerator7 is IDisposable)
				{
					(enumerator7 as IDisposable).Dispose();
				}
				IL_470:
				num2 = 58;
				IEnumerator enumerator8 = ooo__0ooOOO.O.0_O0_.().Controls.GetEnumerator();
				while (enumerator8.MoveNext())
				{
					object obj8 = enumerator8.Current;
					Control control = (Control)obj8;
					IL_496:
					num2 = 59;
					if (control is ControlHolder)
					{
						IL_4A2:
						num2 = 60;
						DataRow dataRow2 = ((ControlHolder)control).O.0_oo.(A_0);
						IL_4B4:
						num2 = 61;
						dataRow2["Page"] = 2;
					}
					IL_4C9:
					num2 = 62;
				}
				IL_4D5:
				num2 = 63;
				if (enumerator8 is IDisposable)
				{
					(enumerator8 as IDisposable).Dispose();
				}
				IL_4ED:
				ooo__0ooOOO = null;
				IL_4F0:
				o_u3002_u3002_u3002_u3002_u3000_u = null;
				IL_4F3:
				num2 = 66;
				result = dataRow;
				IL_4F9:
				goto IL_657;
				IL_4FE:
				int num4 = num5 + 1;
				num5 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num4);
				IL_618:
				goto IL_64C;
				IL_61A:
				num5 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_62A:;
			}
			catch when (endfilter(obj9 is Exception & num != 0 & num5 == 0))
			{
				Exception ex = (Exception)obj10;
				goto IL_61A;
			}
			IL_64C:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_657:
			if (num5 != 0)
			{
				ProjectData.ClearProjectError();
			}
			return result;
		}

		// Token: 0x06003CF6 RID: 15606 RVA: 0x001BCAE4 File Offset: 0x001BACE4
		public void <<EMPTY_NAME>>(object A_0, SplitterCancelEventArgs A_1)
		{
			if (this.oo0___0oOo0.o. == null)
			{
				this.oo0___0oOo0.o. = new o00O000O(this);
			}
		}

		// Token: 0x06003CF7 RID: 15607 RVA: 0x001BCAFA File Offset: 0x001BACFA
		public void <<EMPTY_NAME>>(object A_0, SplitterEventArgs A_1)
		{
			if (this.oo0___0oOo0.o. != null)
			{
				((o\u3002\u3002\u3002\u3002\u3000\u3002)base.FindForm()).oooOOO.o..Add(this.oo0___0oOo0.o.);
				this.oo0___0oOo0.o. = null;
			}
		}

		// Token: 0x17000CE1 RID: 3297
		// (get) Token: 0x06003CF8 RID: 15608 RVA: 0x001BCB26 File Offset: 0x001BAD26
		// (set) Token: 0x06003CF9 RID: 15609 RVA: 0x001BCB2E File Offset: 0x001BAD2E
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

		// Token: 0x06003CFA RID: 15610 RVA: 0x001BCB38 File Offset: 0x001BAD38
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

		// Token: 0x040018FA RID: 6394
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x040018FB RID: 6395
		[CompilerGenerated]
		[AccessedThroughProperty("FocusLabel")]
		private TextBox <<EMPTY_NAME>>;

		// Token: 0x040018FC RID: 6396
		private bool <<EMPTY_NAME>>;

		// Token: 0x040018FD RID: 6397
		private bool <<EMPTY_NAME>>;

		// Token: 0x040018FE RID: 6398
		private bool <<EMPTY_NAME>>;

		// Token: 0x040018FF RID: 6399
		private string <<EMPTY_NAME>>;

		// Token: 0x04001900 RID: 6400
		private DataRow <<EMPTY_NAME>>;

		// Token: 0x04001901 RID: 6401
		private string <<EMPTY_NAME>>;

		// Token: 0x04001902 RID: 6402
		[CompilerGenerated]
		private ControlHolder.O0oooO_ <<EMPTY_NAME>>;

		// Token: 0x04001903 RID: 6403
		[CompilerGenerated]
		private ControlHolder.ooooo_o_oo <<EMPTY_NAME>>;

		// Token: 0x04001904 RID: 6404
		[CompilerGenerated]
		private ControlHolder.OOo_0oOO <<EMPTY_NAME>>;

		// Token: 0x04001905 RID: 6405
		[CompilerGenerated]
		private ControlHolder.o0oo_OO <<EMPTY_NAME>>;

		// Token: 0x04001906 RID: 6406
		internal oo0Oo0Oo <<EMPTY_NAME>>;

		// Token: 0x04001907 RID: 6407
		private Point <<EMPTY_NAME>>;

		// Token: 0x04001908 RID: 6408
		private Point <<EMPTY_NAME>>;

		// Token: 0x04001909 RID: 6409
		private Control <<EMPTY_NAME>>;

		// Token: 0x0400190A RID: 6410
		private bool <<EMPTY_NAME>>;

		// Token: 0x0400190B RID: 6411
		private Control <<EMPTY_NAME>>;

		// Token: 0x0400190C RID: 6412
		private ControlTypeEnum <<EMPTY_NAME>>;

		// Token: 0x0400190D RID: 6413
		private O00 <<EMPTY_NAME>>;

		// Token: 0x0400190E RID: 6414
		private o00O000O <<EMPTY_NAME>>;

		// Token: 0x0400190F RID: 6415
		private oOo_oOoO_oO_0 <<EMPTY_NAME>>;

		// Token: 0x04001910 RID: 6416
		private Point <<EMPTY_NAME>>;

		// Token: 0x04001911 RID: 6417
		private int <<EMPTY_NAME>>;

		// Token: 0x04001912 RID: 6418
		private DateTime <<EMPTY_NAME>>;

		// Token: 0x0200039E RID: 926
		// (Invoke) Token: 0x06003CFE RID: 15614
		public delegate void O0oooO_(ControlHolder A_0);

		// Token: 0x0200039F RID: 927
		// (Invoke) Token: 0x06003D02 RID: 15618
		public delegate void ooooo_o_oo(ControlHolder A_0);

		// Token: 0x020003A0 RID: 928
		// (Invoke) Token: 0x06003D06 RID: 15622
		public delegate void OOo_0oOO(ControlHolder A_0);

		// Token: 0x020003A1 RID: 929
		// (Invoke) Token: 0x06003D0A RID: 15626
		public delegate void o0oo_OO(ControlHolder A_0);
	}
}
