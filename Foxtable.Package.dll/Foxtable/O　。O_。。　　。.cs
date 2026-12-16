using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Foxtable.XLS;
using Microsoft.Office.Interop.Excel;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200044F RID: 1103
	[DesignerGenerated]
	internal partial class O\u3000\u3002O_\u3002\u3002\u3000\u3000\u3002\u3000\u3000 : Form
	{
		// Token: 0x060048A9 RID: 18601 RVA: 0x001EA8B0 File Offset: 0x001E8AB0
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.o_O__.O. != null)
				{
					this.o_O__.O..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x060048AA RID: 18602 RVA: 0x001EA8F0 File Offset: 0x001E8AF0
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.o_O__.O. = new Container();
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(O\u3000\u3002O_\u3002\u3002\u3000\u3000\u3002\u3000\u3000));
			this.O__O_0_.00O00.(new C1Button());
			this.o_0.ooOO.(new C1ComboBox());
			this.o_oOOoo_.o__o.(new System.Windows.Forms.ListBox());
			this.o_0.ooOO.(new System.Windows.Forms.ListBox());
			this.o_0.ooOO.(new C1CheckBox());
			this.o_0.ooOO.(new Timer(this.o_O__.O.));
			this.O_.00.(new C1Button());
			this.OOo.0O_o.(new C1Button());
			this.O_.0_O.(new C1Button());
			this.O__OOOo00.O.(new C1Button());
			this.O0_O_OOO.o.(new C1Button());
			this.ooOo0.0_oO.(new C1Button());
			this.o.o000_.(new C1Button());
			this.O_0.000O_.(new C1Button());
			this.o_00o._O0OooO.(new C1Button());
			this.O0o_O0.o.(new C1Button());
			this.O_O_OO00O0O.__.(new C1Button());
			((ISupportInitialize)this.OOo.O_OoooO0.()).BeginInit();
			((ISupportInitialize)this.O000_0_O.0oOo0.()).BeginInit();
			((ISupportInitialize)this.O000_0_O.0oOo0.()).BeginInit();
			((ISupportInitialize)this.oO_.0o0oo.()).BeginInit();
			((ISupportInitialize)this.o00_._.()).BeginInit();
			((ISupportInitialize)this.ooo_.OoOooO.()).BeginInit();
			((ISupportInitialize)this.O0_OOO.Oo.()).BeginInit();
			((ISupportInitialize)this.o.OOoOoO_OO0.()).BeginInit();
			((ISupportInitialize)this.O0oo0oo__.00.()).BeginInit();
			((ISupportInitialize)this.O__Oo00.o.()).BeginInit();
			((ISupportInitialize)this.O0oOoo.oOOo.()).BeginInit();
			((ISupportInitialize)this.oo00.o0__oO_00.()).BeginInit();
			((ISupportInitialize)this.oO_0.0_0_.()).BeginInit();
			((ISupportInitialize)this.oo.o_O.()).BeginInit();
			base.SuspendLayout();
			this.OOo.O_OoooO0.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.OOo.O_OoooO0.().Location = new System.Drawing.Point(176, 492);
			this.OOo.O_OoooO0.().Name = "Button3";
			this.OOo.O_OoooO0.().Size = new Size(98, 23);
			this.OOo.O_OoooO0.().TabIndex = 4;
			this.OOo.O_OoooO0.().Text = "预览报表";
			this.OOo.O_OoooO0.().UseVisualStyleBackColor = true;
			this.O000_0_O.0oOo0.().AllowSpinLoop = false;
			this.O000_0_O.0oOo0.().Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
			this.O000_0_O.0oOo0.().Cursor = Cursors.Arrow;
			this.O000_0_O.0oOo0.().DropDownStyle = DropDownStyle.DropDownList;
			this.O000_0_O.0oOo0.().GapHeight = 0;
			this.O000_0_O.0oOo0.().ImagePadding = new Padding(0);
			this.O000_0_O.0oOo0.().ItemsDisplayMember = "";
			this.O000_0_O.0oOo0.().ItemsValueMember = "";
			this.O000_0_O.0oOo0.().Location = new System.Drawing.Point(7, 6);
			this.O000_0_O.0oOo0.().Name = "cmbTables";
			this.O000_0_O.0oOo0.().Size = new Size(267, 19);
			this.O000_0_O.0oOo0.().TabIndex = 5;
			this.O000_0_O.0oOo0.().Tag = null;
			this.O000_0_O.0oOo0.().Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
			this.O000_0_O.0oOo0.().FormattingEnabled = true;
			this.O000_0_O.0oOo0.().IntegralHeight = false;
			this.O000_0_O.0oOo0.().ItemHeight = 12;
			this.O000_0_O.0oOo0.().Location = new System.Drawing.Point(7, 29);
			this.O000_0_O.0oOo0.().Name = "lstCols";
			this.O000_0_O.0oOo0.().Size = new Size(267, 217);
			this.O000_0_O.0oOo0.().TabIndex = 6;
			this.O__00.0.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
			this.O__00.0.().FormattingEnabled = true;
			this.O__00.0.().IntegralHeight = false;
			this.O__00.0.().ItemHeight = 12;
			this.O__00.0.().Items.AddRange(new object[]
			{
				"<表名>",
				"<ALL>",
				"<End>",
				"<Index>",
				"<GroupHeader>",
				"<GroupFooter>",
				"<HeaderRow>",
				"<FooterRow>",
				"[%Sum(列名)] - 分页或分组统计",
				"[%表名,Sum(列名)] - 统计关联表",
				"[#表名,Sum(列名)] - 统计已打印行",
				"[$表名,Sum(列名)] - 直接统计",
				"[&列名,X,Y,Width,Height] - 图片列",
				"[&&图片文件, X, Y, Width, Height]"
			});
			this.O__00.0.().Location = new System.Drawing.Point(7, 276);
			this.O__00.0.().Name = "ListBox2";
			this.O__00.0.().Size = new Size(267, 176);
			this.O__00.0.().TabIndex = 7;
			this.O000_0_O.0oOo0.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Left);
			this.O000_0_O.0oOo0.().AutoSize = true;
			this.O000_0_O.0oOo0.().BorderStyle = BorderStyle.None;
			this.O000_0_O.0oOo0.().Location = new System.Drawing.Point(7, 252);
			this.O000_0_O.0oOo0.().Name = "CheckBox1";
			this.O000_0_O.0oOo0.().Size = new Size(60, 16);
			this.O000_0_O.0oOo0.().TabIndex = 8;
			this.O000_0_O.0oOo0.().Text = "方括号";
			this.O000_0_O.0oOo0.().UseVisualStyleBackColor = true;
			this.O000_0_O.0oOo0.().Value = null;
			this.oO_.0o0oo.().Anchor = AnchorStyles.Bottom;
			this.oO_.0o0oo.().Location = new System.Drawing.Point(220, 458);
			this.oO_.0o0oo.().Name = "btnsym9";
			this.oO_.0o0oo.().Size = new Size(25, 23);
			this.oO_.0o0oo.().TabIndex = 24;
			this.oO_.0o0oo.().Text = ",";
			this.oO_.0o0oo.().UseVisualStyleBackColor = true;
			this.o00_._.().Anchor = AnchorStyles.Bottom;
			this.o00_._.().Location = new System.Drawing.Point(193, 458);
			this.o00_._.().Name = "btnsym8";
			this.o00_._.().Size = new Size(25, 23);
			this.o00_._.().TabIndex = 23;
			this.o00_._.().Text = "=";
			this.o00_._.().UseVisualStyleBackColor = true;
			this.ooo_.OoOooO.().Anchor = AnchorStyles.Bottom;
			this.ooo_.OoOooO.().Location = new System.Drawing.Point(60, 458);
			this.ooo_.OoOooO.().Name = "btnsym3";
			this.ooo_.OoOooO.().Size = new Size(25, 23);
			this.ooo_.OoOooO.().TabIndex = 18;
			this.ooo_.OoOooO.().Text = "[]";
			this.ooo_.OoOooO.().UseVisualStyleBackColor = true;
			this.O0_OOO.Oo.().Anchor = AnchorStyles.Bottom;
			this.O0_OOO.Oo.().Location = new System.Drawing.Point(167, 458);
			this.O0_OOO.Oo.().Name = "btnsym7";
			this.O0_OOO.Oo.().Size = new Size(25, 23);
			this.O0_OOO.Oo.().TabIndex = 22;
			this.O0_OOO.Oo.().Text = "/";
			this.O0_OOO.Oo.().UseVisualStyleBackColor = true;
			this.o.OOoOoO_OO0.().Anchor = AnchorStyles.Bottom;
			this.o.OOoOoO_OO0.().Location = new System.Drawing.Point(140, 458);
			this.o.OOoOoO_OO0.().Name = "btnsym6";
			this.o.OOoOoO_OO0.().Size = new Size(25, 23);
			this.o.OOoOoO_OO0.().TabIndex = 21;
			this.o.OOoOoO_OO0.().Text = "*";
			this.o.OOoOoO_OO0.().UseVisualStyleBackColor = true;
			this.O0oo0oo__.00.().Anchor = AnchorStyles.Bottom;
			this.O0oo0oo__.00.().Location = new System.Drawing.Point(113, 458);
			this.O0oo0oo__.00.().Name = "btnsym4";
			this.O0oo0oo__.00.().Size = new Size(25, 23);
			this.O0oo0oo__.00.().TabIndex = 20;
			this.O0oo0oo__.00.().Text = "-";
			this.O0oo0oo__.00.().UseVisualStyleBackColor = true;
			this.O__Oo00.o.().Anchor = AnchorStyles.Bottom;
			this.O__Oo00.o.().Location = new System.Drawing.Point(87, 458);
			this.O__Oo00.o.().Name = "btnsym5";
			this.O__Oo00.o.().Size = new Size(25, 23);
			this.O__Oo00.o.().TabIndex = 19;
			this.O__Oo00.o.().Text = "+";
			this.O__Oo00.o.().UseVisualStyleBackColor = true;
			this.O0oOoo.oOOo.().Anchor = AnchorStyles.Bottom;
			this.O0oOoo.oOOo.().Location = new System.Drawing.Point(33, 458);
			this.O0oOoo.oOOo.().Name = "btnsym2";
			this.O0oOoo.oOOo.().Size = new Size(25, 23);
			this.O0oOoo.oOOo.().TabIndex = 17;
			this.O0oOoo.oOOo.().Text = "<>";
			this.O0oOoo.oOOo.().UseVisualStyleBackColor = true;
			this.oo00.o0__oO_00.().Anchor = AnchorStyles.Bottom;
			this.oo00.o0__oO_00.().Location = new System.Drawing.Point(7, 458);
			this.oo00.o0__oO_00.().Name = "btnsym1";
			this.oo00.o0__oO_00.().Size = new Size(25, 23);
			this.oo00.o0__oO_00.().TabIndex = 16;
			this.oo00.o0__oO_00.().Text = "\"\"";
			this.oo00.o0__oO_00.().UseVisualStyleBackColor = true;
			this.oO_0.0_0_.().Anchor = AnchorStyles.Bottom;
			this.oO_0.0_0_.().Location = new System.Drawing.Point(247, 458);
			this.oO_0.0_0_.().Name = "btnsym10";
			this.oO_0.0_0_.().Size = new Size(25, 23);
			this.oO_0.0_0_.().TabIndex = 25;
			this.oO_0.0_0_.().Text = "&&";
			this.oO_0.0_0_.().UseVisualStyleBackColor = true;
			this.oo.o_O.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Left);
			this.oo.o_O.().Location = new System.Drawing.Point(7, 492);
			this.oo.o_O.().Name = "Button1";
			this.oo.o_O.().Size = new Size(57, 23);
			this.oo.o_O.().TabIndex = 26;
			this.oo.o_O.().Text = "转半角";
			this.oo.o_O.().UseVisualStyleBackColor = true;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(280, 517);
			base.Controls.Add(this.oo.o_O.());
			base.Controls.Add(this.oO_0.0_0_.());
			base.Controls.Add(this.oO_.0o0oo.());
			base.Controls.Add(this.o00_._.());
			base.Controls.Add(this.ooo_.OoOooO.());
			base.Controls.Add(this.O0_OOO.Oo.());
			base.Controls.Add(this.o.OOoOoO_OO0.());
			base.Controls.Add(this.O0oo0oo__.00.());
			base.Controls.Add(this.O__Oo00.o.());
			base.Controls.Add(this.O0oOoo.oOOo.());
			base.Controls.Add(this.oo00.o0__oO_00.());
			base.Controls.Add(this.O000_0_O.0oOo0.());
			base.Controls.Add(this.O__00.0.());
			base.Controls.Add(this.O000_0_O.0oOo0.());
			base.Controls.Add(this.O000_0_O.0oOo0.());
			base.Controls.Add(this.OOo.O_OoooO0.());
			base.Icon = (System.Drawing.Icon)componentResourceManager.GetObject("$this.Icon");
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "o.o00.OO.";
			base.ShowInTaskbar = false;
			this.Text = "Excel报表模版辅助设计器";
			((ISupportInitialize)this.OOo.O_OoooO0.()).EndInit();
			((ISupportInitialize)this.O000_0_O.0oOo0.()).EndInit();
			((ISupportInitialize)this.O000_0_O.0oOo0.()).EndInit();
			((ISupportInitialize)this.oO_.0o0oo.()).EndInit();
			((ISupportInitialize)this.o00_._.()).EndInit();
			((ISupportInitialize)this.ooo_.OoOooO.()).EndInit();
			((ISupportInitialize)this.O0_OOO.Oo.()).EndInit();
			((ISupportInitialize)this.o.OOoOoO_OO0.()).EndInit();
			((ISupportInitialize)this.O0oo0oo__.00.()).EndInit();
			((ISupportInitialize)this.O__Oo00.o.()).EndInit();
			((ISupportInitialize)this.O0oOoo.oOOo.()).EndInit();
			((ISupportInitialize)this.oo00.o0__oO_00.()).EndInit();
			((ISupportInitialize)this.oO_0.0_0_.()).EndInit();
			((ISupportInitialize)this.oo.o_O.()).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x060048AB RID: 18603 RVA: 0x001EB4CC File Offset: 0x001E96CC
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o0o.ooooOo0_.;
		}

		// Token: 0x060048AC RID: 18604 RVA: 0x001EB4D4 File Offset: 0x001E96D4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oO_0.0_0_.);
			C1Button c1Button = this.o0o.ooooOo0_.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o0o.ooooOo0_. = A_0;
			c1Button = this.o0o.ooooOo0_.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x060048AD RID: 18605 RVA: 0x001EB517 File Offset: 0x001E9717
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.o0o.ooooOo0_.;
		}

		// Token: 0x060048AE RID: 18606 RVA: 0x001EB520 File Offset: 0x001E9720
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			EventHandler value = new EventHandler(this.o.oO00.);
			C1ComboBox c1ComboBox = this.o0o.ooooOo0_.;
			if (c1ComboBox != null)
			{
				c1ComboBox.SelectedIndexChanged -= value;
			}
			this.o0o.ooooOo0_. = A_0;
			c1ComboBox = this.o0o.ooooOo0_.;
			if (c1ComboBox != null)
			{
				c1ComboBox.SelectedIndexChanged += value;
			}
		}

		// Token: 0x060048AF RID: 18607 RVA: 0x001EB563 File Offset: 0x001E9763
		[CompilerGenerated]
		internal virtual System.Windows.Forms.ListBox <<EMPTY_NAME>>()
		{
			return this.o_O__.O.;
		}

		// Token: 0x060048B0 RID: 18608 RVA: 0x001EB56C File Offset: 0x001E976C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(System.Windows.Forms.ListBox A_0)
		{
			MouseEventHandler value = new MouseEventHandler(this.O__00.0.);
			System.Windows.Forms.ListBox listBox = this.o_O__.O.;
			if (listBox != null)
			{
				listBox.MouseDoubleClick -= value;
			}
			this.o_O__.O. = A_0;
			listBox = this.o_O__.O.;
			if (listBox != null)
			{
				listBox.MouseDoubleClick += value;
			}
		}

		// Token: 0x060048B1 RID: 18609 RVA: 0x001EB5AF File Offset: 0x001E97AF
		[CompilerGenerated]
		internal virtual System.Windows.Forms.ListBox <<EMPTY_NAME>>()
		{
			return this.o_ooo0.OOO.;
		}

		// Token: 0x060048B2 RID: 18610 RVA: 0x001EB5B8 File Offset: 0x001E97B8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(System.Windows.Forms.ListBox A_0)
		{
			MouseEventHandler value = new MouseEventHandler(this.O000_0_O.0oOo0.);
			System.Windows.Forms.ListBox listBox = this.o_ooo0.OOO.;
			if (listBox != null)
			{
				listBox.MouseDoubleClick -= value;
			}
			this.o_ooo0.OOO. = A_0;
			listBox = this.o_ooo0.OOO.;
			if (listBox != null)
			{
				listBox.MouseDoubleClick += value;
			}
		}

		// Token: 0x060048B3 RID: 18611 RVA: 0x001EB5FB File Offset: 0x001E97FB
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.o0o.ooooOo0_.;
		}

		// Token: 0x060048B4 RID: 18612 RVA: 0x001EB603 File Offset: 0x001E9803
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			this.o0o.ooooOo0_. = A_0;
		}

		// Token: 0x060048B5 RID: 18613 RVA: 0x001EB60C File Offset: 0x001E980C
		[CompilerGenerated]
		internal virtual Timer <<EMPTY_NAME>>()
		{
			return this.o_O__.O.;
		}

		// Token: 0x060048B6 RID: 18614 RVA: 0x001EB614 File Offset: 0x001E9814
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Timer A_0)
		{
			EventHandler value = new EventHandler(this.oo_._0_oOooo.);
			Timer timer = this.o_O__.O.;
			if (timer != null)
			{
				timer.Tick -= value;
			}
			this.o_O__.O. = A_0;
			timer = this.o_O__.O.;
			if (timer != null)
			{
				timer.Tick += value;
			}
		}

		// Token: 0x060048B7 RID: 18615 RVA: 0x001EB657 File Offset: 0x001E9857
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o__._ooO0oO.;
		}

		// Token: 0x060048B8 RID: 18616 RVA: 0x001EB660 File Offset: 0x001E9860
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oooO_Oo._O_.);
			C1Button c1Button = this.o__._ooO0oO.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o__._ooO0oO. = A_0;
			c1Button = this.o__._ooO0oO.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x060048B9 RID: 18617 RVA: 0x001EB6A3 File Offset: 0x001E98A3
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o._OoO.;
		}

		// Token: 0x060048BA RID: 18618 RVA: 0x001EB6AC File Offset: 0x001E98AC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oooO_Oo._O_.);
			C1Button c1Button = this.o._OoO.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o._OoO. = A_0;
			c1Button = this.o._OoO.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x060048BB RID: 18619 RVA: 0x001EB6EF File Offset: 0x001E98EF
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oO.OO_OOOo_0_0.;
		}

		// Token: 0x060048BC RID: 18620 RVA: 0x001EB6F8 File Offset: 0x001E98F8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oooO_Oo._O_.);
			C1Button c1Button = this.oO.OO_OOOo_0_0.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.oO.OO_OOOo_0_0. = A_0;
			c1Button = this.oO.OO_OOOo_0_0.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x060048BD RID: 18621 RVA: 0x001EB73B File Offset: 0x001E993B
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O_o.0o.;
		}

		// Token: 0x060048BE RID: 18622 RVA: 0x001EB744 File Offset: 0x001E9944
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oooO_Oo._O_.);
			C1Button o_o.0o. = this.O_o.0o.;
			if (o_o.0o. != null)
			{
				o_o.0o..Click -= value;
			}
			this.O_o.0o. = A_0;
			o_o.0o. = this.O_o.0o.;
			if (o_o.0o. != null)
			{
				o_o.0o..Click += value;
			}
		}

		// Token: 0x060048BF RID: 18623 RVA: 0x001EB787 File Offset: 0x001E9987
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o0Oooo_Oo._.;
		}

		// Token: 0x060048C0 RID: 18624 RVA: 0x001EB790 File Offset: 0x001E9990
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oooO_Oo._O_.);
			C1Button c1Button = this.o0Oooo_Oo._.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o0Oooo_Oo._. = A_0;
			c1Button = this.o0Oooo_Oo._.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x060048C1 RID: 18625 RVA: 0x001EB7D3 File Offset: 0x001E99D3
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oOooOO.O___.;
		}

		// Token: 0x060048C2 RID: 18626 RVA: 0x001EB7DC File Offset: 0x001E99DC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oooO_Oo._O_.);
			C1Button c1Button = this.oOooOO.O___.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.oOooOO.O___. = A_0;
			c1Button = this.oOooOO.O___.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x060048C3 RID: 18627 RVA: 0x001EB81F File Offset: 0x001E9A1F
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.OO.O0__O.;
		}

		// Token: 0x060048C4 RID: 18628 RVA: 0x001EB828 File Offset: 0x001E9A28
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oooO_Oo._O_.);
			C1Button oo.O0__O. = this.OO.O0__O.;
			if (oo.O0__O. != null)
			{
				oo.O0__O..Click -= value;
			}
			this.OO.O0__O. = A_0;
			oo.O0__O. = this.OO.O0__O.;
			if (oo.O0__O. != null)
			{
				oo.O0__O..Click += value;
			}
		}

		// Token: 0x060048C5 RID: 18629 RVA: 0x001EB86B File Offset: 0x001E9A6B
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.Oo0o0_._.;
		}

		// Token: 0x060048C6 RID: 18630 RVA: 0x001EB874 File Offset: 0x001E9A74
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oooO_Oo._O_.);
			C1Button oo0o0_._. = this.Oo0o0_._.;
			if (oo0o0_._. != null)
			{
				oo0o0_._..Click -= value;
			}
			this.Oo0o0_._. = A_0;
			oo0o0_._. = this.Oo0o0_._.;
			if (oo0o0_._. != null)
			{
				oo0o0_._..Click += value;
			}
		}

		// Token: 0x060048C7 RID: 18631 RVA: 0x001EB8B7 File Offset: 0x001E9AB7
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oO0.O0O00O.;
		}

		// Token: 0x060048C8 RID: 18632 RVA: 0x001EB8C0 File Offset: 0x001E9AC0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oooO_Oo._O_.);
			C1Button c1Button = this.oO0.O0O00O.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.oO0.O0O00O. = A_0;
			c1Button = this.oO0.O0O00O.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x060048C9 RID: 18633 RVA: 0x001EB903 File Offset: 0x001E9B03
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o0O_.000.;
		}

		// Token: 0x060048CA RID: 18634 RVA: 0x001EB90C File Offset: 0x001E9B0C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oooO_Oo._O_.);
			C1Button c1Button = this.o0O_.000.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o0O_.000. = A_0;
			c1Button = this.o0O_.000.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x060048CB RID: 18635 RVA: 0x001EB94F File Offset: 0x001E9B4F
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.OO_O0__.__.;
		}

		// Token: 0x060048CC RID: 18636 RVA: 0x001EB958 File Offset: 0x001E9B58
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oo00.o0__oO_00.);
			C1Button oo_O0__.__. = this.OO_O0__.__.;
			if (oo_O0__.__. != null)
			{
				oo_O0__.__..Click -= value;
			}
			this.OO_O0__.__. = A_0;
			oo_O0__.__. = this.OO_O0__.__.;
			if (oo_O0__.__. != null)
			{
				oo_O0__.__..Click += value;
			}
		}

		// Token: 0x060048CD RID: 18637
		[DllImport("user32", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
		private static extern int SetForegroundWindow(int A_0);

		// Token: 0x060048CE RID: 18638 RVA: 0x001EB99C File Offset: 0x001E9B9C
		private void <<EMPTY_NAME>>(object A_0, FormClosingEventArgs A_1)
		{
			try
			{
				if (this.o_O__.O. != null && (this.o_O__.O..Visible || !this.o_O__.O..Visible))
				{
					try
					{
						foreach (object obj in this.o_O__.O..Workbooks)
						{
							((Workbook)obj).Save();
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
					if (this.o_O__.O..Workbooks.Count > 0)
					{
						this.o_O__.O..Workbooks.Close();
					}
					this.o_O__.O..Quit();
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060048CF RID: 18639 RVA: 0x001EBA6C File Offset: 0x001E9C6C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			base.TopMost = true;
			base.Location = new System.Drawing.Point((int)(SysInfo.ScreenWidth - (long)base.Width - 30L), 60);
			this.o_O__.O. = new ApplicationClass();
			this.o_O__.O..WindowState = XlWindowState.xlMaximized;
			this.o_O__.O..Visible = true;
			this.o_O__.O..Workbooks.Open(this.o_ooo0.OOO., RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value));
			O\u3000\u3002O_\u3002\u3002\u3000\u3000\u3002\u3000\u3000.SetForegroundWindow(this.o_O__.O..Hwnd);
			try
			{
				foreach (DataTable dataTable in OO_00oOO.DataTables)
				{
					this.O000_0_O.0oOo0.().Items.Add(dataTable.Name);
					if (Operators.CompareString(dataTable.Name, OO_00oOO.MainTable.DataTable.Name, true) == 0)
					{
						this.O000_0_O.0oOo0.().SelectedIndex = this.O000_0_O.0oOo0.().Items.Count - 1;
					}
				}
			}
			finally
			{
				IEnumerator<DataTable> enumerator;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
			}
			if (this.O000_0_O.0oOo0.().SelectedIndex == -1)
			{
				this.O000_0_O.0oOo0.().SelectedIndex = 0;
			}
			this.O000_0_O.0oOo0.().Enabled = true;
		}

		// Token: 0x060048D0 RID: 18640 RVA: 0x001EBC2C File Offset: 0x001E9E2C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			try
			{
				if (!this.o_O__.O..Visible)
				{
					base.Close();
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060048D1 RID: 18641 RVA: 0x001EBC6C File Offset: 0x001E9E6C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			string text = OO_00oOO.ProjectPath + "Reports\\";
			if (!OO_00oOO.FileSys.DirectoryExists(text))
			{
				OO_00oOO.FileSys.CreateDirectory(text);
			}
			string text2 = text + "_" + OO_00oOO.FileSys.GetName(this.o_ooo0.OOO.);
			if (this.o_O__.O..Workbooks.Count > 1)
			{
				try
				{
					foreach (object obj in this.o_O__.O..Workbooks)
					{
						Workbook workbook = (Workbook)obj;
						if (Operators.CompareString(workbook.FullName, text2, true) == 0)
						{
							workbook.Close(RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value));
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
			this.OOo.O_OoooO0.().Enabled = false;
			this.o_O__.O..Workbooks[1].Save();
			Book book = new Book(this.o_O__.O..Workbooks[1].FullName);
			book.Build(new int[0]);
			book.Save(text2);
			this.o_O__.O..Workbooks.Open(text2, RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value));
			O\u3000\u3002O_\u3002\u3002\u3000\u3000\u3002\u3000\u3000.SetForegroundWindow(this.o_O__.O..Hwnd);
			this.OOo.O_OoooO0.().Enabled = true;
		}

		// Token: 0x060048D2 RID: 18642 RVA: 0x001EBE6C File Offset: 0x001EA06C
		public O\u3000\u3002O_\u3002\u3002\u3000\u3000\u3002\u3000\u3000(string A_0)
		{
			base.FormClosing += this.oo00.o0__oO_00.;
			base.Load += this.Oo.O_o.;
			base.FormClosed += this.oo00.o0__oO_00.;
			this.o_O__.O. = Path.GetTempFileName();
			this.O000_0_O.0oOo0.();
			this.o_ooo0.OOO. = A_0;
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "Office2016White");
			Main.O0.oOO00..O_00_ooO_o_.O.("MacBlue", new object[]
			{
				this.OOo.O_OoooO0.()
			});
		}

		// Token: 0x060048D3 RID: 18643 RVA: 0x001EBF00 File Offset: 0x001EA100
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.O000_0_O.0oOo0.().Items.Clear();
			try
			{
				foreach (DataCol dataCol in OO_00oOO.DataTables[this.O000_0_O.0oOo0.().SelectedItem.ToString()].DataCols)
				{
					this.O000_0_O.0oOo0.().Items.Add(dataCol.Name);
				}
			}
			finally
			{
				IEnumerator<DataCol> enumerator;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
			}
			this.O000_0_O.0oOo0.().SelectedIndex = 0;
		}

		// Token: 0x060048D4 RID: 18644 RVA: 0x001EBF94 File Offset: 0x001EA194
		private void <<EMPTY_NAME>>(object A_0, MouseEventArgs A_1)
		{
			O\u3000\u3002O_\u3002\u3002\u3000\u3000\u3002\u3000\u3000.SetForegroundWindow(this.o_O__.O..Hwnd);
			this.o_O__.O..SendKeys("{ESC}", Missing.Value);
			if (this.O000_0_O.0oOo0.().SelectedItem != null && this.o_O__.O..ActiveCell != null)
			{
				if (!this.O000_0_O.0oOo0.().Checked)
				{
					this.o_O__.O..ActiveCell.set_Value(RuntimeHelpers.GetObjectValue(Missing.Value), this.O000_0_O.0oOo0.().SelectedItem.ToString());
					return;
				}
				this.o_O__.O..ActiveCell.set_Value(RuntimeHelpers.GetObjectValue(Missing.Value), "[" + this.O000_0_O.0oOo0.().SelectedItem.ToString() + "]");
			}
		}

		// Token: 0x060048D5 RID: 18645 RVA: 0x001EC054 File Offset: 0x001EA254
		private void <<EMPTY_NAME>>(object A_0, MouseEventArgs A_1)
		{
			O\u3000\u3002O_\u3002\u3002\u3000\u3000\u3002\u3000\u3000.SetForegroundWindow(this.o_O__.O..Hwnd);
			this.o_O__.O..SendKeys("{ESC}", Missing.Value);
			if (this.O__00.0.().SelectedItem != null)
			{
				string text = this.O__00.0.().SelectedItem.ToString();
				string text2 = this.O000_0_O.0oOo0.().Text;
				string text3 = "";
				if (text.IndexOf("-") > 0)
				{
					text = text.Substring(0, text.IndexOf("-") - 2) + "]";
				}
				if (this.O000_0_O.0oOo0.().SelectedIndex > -1)
				{
					text3 = this.O000_0_O.0oOo0.().SelectedItem.ToString();
				}
				text = text.Replace("表名", text2);
				if (Operators.CompareString(text3, "", true) > 0)
				{
					text = text.Replace("列名", text3);
				}
				if (this.o_O__.O..ActiveCell != null)
				{
					this.o_O__.O..ActiveCell.set_Value(RuntimeHelpers.GetObjectValue(Missing.Value), text);
				}
			}
		}

		// Token: 0x060048D6 RID: 18646 RVA: 0x001EC158 File Offset: 0x001EA358
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			O\u3000\u3002O_\u3002\u3002\u3000\u3000\u3002\u3000\u3000.SetForegroundWindow(this.o_O__.O..Hwnd);
			this.o_O__.O..SendKeys("{ESC}", Missing.Value);
			if (this.o_O__.O..ActiveCell != null)
			{
				this.o_O__.O..ActiveCell.set_Value(RuntimeHelpers.GetObjectValue(Missing.Value), ((System.Windows.Forms.Button)A_0).Text);
			}
		}

		// Token: 0x060048D7 RID: 18647 RVA: 0x001EC1C0 File Offset: 0x001EA3C0
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			O\u3000\u3002O_\u3002\u3002\u3000\u3000\u3002\u3000\u3000.SetForegroundWindow(this.o_O__.O..Hwnd);
			this.o_O__.O..SendKeys("{ESC}", Missing.Value);
			if (this.o_O__.O..ActiveCell != null && Operators.CompareString(this.o_O__.O..ActiveCell.Text.ToString(), "", true) > 0)
			{
				this.o_O__.O..ActiveCell.set_Value(RuntimeHelpers.GetObjectValue(Missing.Value), Strings.StrConv(this.o_O__.O..ActiveCell.Text.ToString(), VbStrConv.Narrow, 0));
			}
		}

		// Token: 0x060048D8 RID: 18648 RVA: 0x001EC259 File Offset: 0x001EA459
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x04001DAE RID: 7598
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04001DAF RID: 7599
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001DB0 RID: 7600
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x04001DB1 RID: 7601
		[CompilerGenerated]
		private System.Windows.Forms.ListBox <<EMPTY_NAME>>;

		// Token: 0x04001DB2 RID: 7602
		[CompilerGenerated]
		private System.Windows.Forms.ListBox <<EMPTY_NAME>>;

		// Token: 0x04001DB3 RID: 7603
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x04001DB4 RID: 7604
		[CompilerGenerated]
		private Timer <<EMPTY_NAME>>;

		// Token: 0x04001DB5 RID: 7605
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001DB6 RID: 7606
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001DB7 RID: 7607
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001DB8 RID: 7608
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001DB9 RID: 7609
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001DBA RID: 7610
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001DBB RID: 7611
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001DBC RID: 7612
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001DBD RID: 7613
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001DBE RID: 7614
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001DBF RID: 7615
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001DC0 RID: 7616
		private Microsoft.Office.Interop.Excel.Application <<EMPTY_NAME>>;

		// Token: 0x04001DC1 RID: 7617
		private string <<EMPTY_NAME>>;

		// Token: 0x04001DC2 RID: 7618
		private string <<EMPTY_NAME>>;
	}
}
