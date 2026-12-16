using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000367 RID: 871
	[DesignerGenerated]
	internal partial class O__\u3002\u3002\u3000\u3000\u3002\u3002 : Form
	{
		// Token: 0x06003675 RID: 13941 RVA: 0x0017AC18 File Offset: 0x00178E18
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.oOo_.o_oO0o. != null)
				{
					this.oOo_.o_oO0o..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x06003676 RID: 13942 RVA: 0x0017AC58 File Offset: 0x00178E58
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.ooO_o.O.(new Label());
			this.oo_o0Ooo0._.(new C1ComboBox());
			this.OOo_OOO_O._.(new C1Button());
			this.OOoO0Ooo0__.O0.(new C1Button());
			this.O.O_oOO_.(new C1ComboBox());
			this.OO0.__0o.(new C1CheckBox());
			this.OOo_OOO_O._.(new Label());
			this.O00._o0Oo0Oo.(new Label());
			this.ooO_o.O.(new C1ComboBox());
			this.OOo__.00.(new C1Button());
			this.OO0.__0o.(new C1ComboBox());
			this.oo__o.ooo.(new C1ComboBox());
			this.oo__o.ooo.(new Label());
			this.O.0o_O_OO0_O__.(new Label());
			this.O.O_oOO_.(new C1Button());
			base.SuspendLayout();
			this.Oo_O.OOOoo.().AutoSize = true;
			this.Oo_O.OOOoo.().Location = new Point(12, 16);
			this.Oo_O.OOOoo.().Name = "Label1";
			this.Oo_O.OOOoo.().Size = new Size(59, 12);
			this.Oo_O.OOOoo.().TabIndex = 0;
			this.Oo_O.OOOoo.().Text = "查找内容:";
			this.Oo_O.OOOoo.().Location = new Point(77, 12);
			this.Oo_O.OOOoo.().Name = "ContentFind";
			this.Oo_O.OOOoo.().Size = new Size(319, 20);
			this.Oo_O.OOOoo.().TabIndex = 0;
			this.O.oo_.().Location = new Point(413, 12);
			this.O.oo_.().Name = "FindNext";
			this.O.oo_.().Size = new Size(98, 23);
			this.O.oo_.().TabIndex = 6;
			this.O.oo_.().Text = "查找下一个";
			this.O.oo_.().UseVisualStyleBackColor = true;
			this.o0Oo_0.O_o.().Location = new Point(413, 42);
			this.o0Oo_0.O_o.().Name = "Button2";
			this.o0Oo_0.O_o.().Size = new Size(98, 23);
			this.o0Oo_0.O_o.().TabIndex = 7;
			this.o0Oo_0.O_o.().Text = "替换";
			this.o0Oo_0.O_o.().UseVisualStyleBackColor = true;
			this.ooO.0.().DropDownStyle = DropDownStyle.DropDownList;
			this.ooO.0.().Location = new Point(77, 39);
			this.ooO.0.().Name = "ColList";
			this.ooO.0.().Size = new Size(203, 20);
			this.ooO.0.().TabIndex = 1;
			this.o00o_oOOo._0o0.().AutoSize = true;
			this.o00o_oOOo._0o0.().Checked = true;
			this.o00o_oOOo._0o0.().CheckState = CheckState.Checked;
			this.o00o_oOOo._0o0.().Location = new Point(77, 93);
			this.o00o_oOOo._0o0.().Name = "CaseSensitive";
			this.o00o_oOOo._0o0.().Size = new Size(84, 16);
			this.o00o_oOOo._0o0.().TabIndex = 3;
			this.o00o_oOOo._0o0.().Text = "区分大小写";
			this.o00o_oOOo._0o0.().UseVisualStyleBackColor = true;
			this.O_0_o._Oo__o_o.().AutoSize = true;
			this.O_0_o._Oo__o_o.().Location = new Point(12, 43);
			this.O_0_o._Oo__o_o.().Name = "Label2";
			this.O_0_o._Oo__o_o.().Size = new Size(59, 12);
			this.O_0_o._Oo__o_o.().TabIndex = 10;
			this.O_0_o._Oo__o_o.().Text = "查找位置:";
			this.ooo._0o_o0oo.().AutoSize = true;
			this.ooo._0o_o0oo.().Location = new Point(12, 70);
			this.ooo._0o_o0oo.().Name = "Label3";
			this.ooo._0o_o0oo.().Size = new Size(59, 12);
			this.ooo._0o_o0oo.().TabIndex = 11;
			this.ooo._0o_o0oo.().Text = "匹配方式:";
			this.O_0_o._Oo__o_o.().AccessibleRole = AccessibleRole.None;
			this.O_0_o._Oo__o_o.().DropDownStyle = DropDownStyle.DropDownList;
			this.O_0_o._Oo__o_o.().Items.AddRange(new object[]
			{
				"完全匹配",
				"开始位置",
				"结束位置",
				"任意位置"
			});
			this.O_0_o._Oo__o_o.().Location = new Point(77, 66);
			this.O_0_o._Oo__o_o.().Name = "MatchMode";
			this.O_0_o._Oo__o_o.().Size = new Size(121, 20);
			this.O_0_o._Oo__o_o.().TabIndex = 2;
			this.ooo00___.00_.().AccessibleRole = AccessibleRole.None;
			this.ooo00___.00_.().Location = new Point(413, 131);
			this.ooo00___.00_.().Name = "cmdReplace";
			this.ooo00___.00_.().Size = new Size(97, 23);
			this.ooo00___.00_.().TabIndex = 8;
			this.ooo00___.00_.().Text = "替换";
			this.ooo00___.00_.().UseVisualStyleBackColor = true;
			this.O.oo_.().Location = new Point(77, 133);
			this.O.oo_.().Name = "ContentReplace";
			this.O.oo_.().Size = new Size(319, 20);
			this.O.oo_.().TabIndex = 4;
			this.ooo._0o_o0oo.().DropDownStyle = DropDownStyle.DropDownList;
			this.ooo._0o_o0oo.().Items.AddRange(new object[]
			{
				"全部内容",
				"匹配内容"
			});
			this.ooo._0o_o0oo.().Location = new Point(77, 161);
			this.ooo._0o_o0oo.().Name = "ReplaceMode";
			this.ooo._0o_o0oo.().Size = new Size(121, 20);
			this.ooo._0o_o0oo.().TabIndex = 5;
			this.O.oo_.().AutoSize = true;
			this.O.oo_.().Location = new Point(12, 137);
			this.O.oo_.().Name = "Label4";
			this.O.oo_.().Size = new Size(47, 12);
			this.O.oo_.().TabIndex = 19;
			this.O.oo_.().Text = "替换为:";
			this.oo0o._00o.().AutoSize = true;
			this.oo0o._00o.().Location = new Point(12, 165);
			this.oo0o._00o.().Name = "Label5";
			this.oo0o._00o.().Size = new Size(59, 12);
			this.oo0o._00o.().TabIndex = 21;
			this.oo0o._00o.().Text = "替换方式:";
			this.ooO.0.().Location = new Point(413, 160);
			this.ooO.0.().Name = "cmdReplaceAll";
			this.ooO.0.().Size = new Size(98, 23);
			this.ooO.0.().TabIndex = 9;
			this.ooO.0.().Text = "全部替换";
			this.ooO.0.().UseVisualStyleBackColor = true;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(522, 194);
			base.Controls.Add(this.ooo00___.00_.());
			base.Controls.Add(this.O.oo_.());
			base.Controls.Add(this.ooo._0o_o0oo.());
			base.Controls.Add(this.O.oo_.());
			base.Controls.Add(this.oo0o._00o.());
			base.Controls.Add(this.ooO.0.());
			base.Controls.Add(this.O_0_o._Oo__o_o.());
			base.Controls.Add(this.ooo._0o_o0oo.());
			base.Controls.Add(this.O_0_o._Oo__o_o.());
			base.Controls.Add(this.o00o_oOOo._0o0.());
			base.Controls.Add(this.ooO.0.());
			base.Controls.Add(this.o0Oo_0.O_o.());
			base.Controls.Add(this.O.oo_.());
			base.Controls.Add(this.Oo_O.OOOoo.());
			base.Controls.Add(this.Oo_O.OOOoo.());
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "OO0...Oo";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "查找";
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x06003677 RID: 13943 RVA: 0x0017B482 File Offset: 0x00179682
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O.O_O__0o0ooO0.;
		}

		// Token: 0x06003678 RID: 13944 RVA: 0x0017B48A File Offset: 0x0017968A
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O.O_O__0o0ooO0. = A_0;
		}

		// Token: 0x06003679 RID: 13945 RVA: 0x0017B493 File Offset: 0x00179693
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.O.O_O__0o0ooO0.;
		}

		// Token: 0x0600367A RID: 13946 RVA: 0x0017B49C File Offset: 0x0017969C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			EventHandler value = new EventHandler(this.o.0_0oO_.);
			C1ComboBox o.O_O__0o0ooO0. = this.O.O_O__0o0ooO0.;
			if (o.O_O__0o0ooO0. != null)
			{
				o.O_O__0o0ooO0..TextChanged -= value;
			}
			this.O.O_O__0o0ooO0. = A_0;
			o.O_O__0o0ooO0. = this.O.O_O__0o0ooO0.;
			if (o.O_O__0o0ooO0. != null)
			{
				o.O_O__0o0ooO0..TextChanged += value;
			}
		}

		// Token: 0x0600367B RID: 13947 RVA: 0x0017B4DF File Offset: 0x001796DF
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O.O_O__0o0ooO0.;
		}

		// Token: 0x0600367C RID: 13948 RVA: 0x0017B4E8 File Offset: 0x001796E8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oOO._OO0_00_O.);
			C1Button o.O_O__0o0ooO0. = this.O.O_O__0o0ooO0.;
			if (o.O_O__0o0ooO0. != null)
			{
				o.O_O__0o0ooO0..Click -= value;
			}
			this.O.O_O__0o0ooO0. = A_0;
			o.O_O__0o0ooO0. = this.O.O_O__0o0ooO0.;
			if (o.O_O__0o0ooO0. != null)
			{
				o.O_O__0o0ooO0..Click += value;
			}
		}

		// Token: 0x0600367D RID: 13949 RVA: 0x0017B52B File Offset: 0x0017972B
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O00._o0Oo0Oo.;
		}

		// Token: 0x0600367E RID: 13950 RVA: 0x0017B534 File Offset: 0x00179734
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oOoO_0.00oOo.);
			C1Button o00._o0Oo0Oo. = this.O00._o0Oo0Oo.;
			if (o00._o0Oo0Oo. != null)
			{
				o00._o0Oo0Oo..Click -= value;
			}
			this.O00._o0Oo0Oo. = A_0;
			o00._o0Oo0Oo. = this.O00._o0Oo0Oo.;
			if (o00._o0Oo0Oo. != null)
			{
				o00._o0Oo0Oo..Click += value;
			}
		}

		// Token: 0x0600367F RID: 13951 RVA: 0x0017B577 File Offset: 0x00179777
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.o.o0_Oo0__o.;
		}

		// Token: 0x06003680 RID: 13952 RVA: 0x0017B580 File Offset: 0x00179780
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			EventHandler value = new EventHandler(this.oo0_0oO.o0Ooo.);
			C1ComboBox c1ComboBox = this.o.o0_Oo0__o.;
			if (c1ComboBox != null)
			{
				c1ComboBox.SelectedIndexChanged -= value;
			}
			this.o.o0_Oo0__o. = A_0;
			c1ComboBox = this.o.o0_Oo0__o.;
			if (c1ComboBox != null)
			{
				c1ComboBox.SelectedIndexChanged += value;
			}
		}

		// Token: 0x06003681 RID: 13953 RVA: 0x0017B5C3 File Offset: 0x001797C3
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.O.O_O__0o0ooO0.;
		}

		// Token: 0x06003682 RID: 13954 RVA: 0x0017B5CC File Offset: 0x001797CC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			EventHandler value = new EventHandler(this.o__.0OO.);
			C1CheckBox o.O_O__0o0ooO0. = this.O.O_O__0o0ooO0.;
			if (o.O_O__0o0ooO0. != null)
			{
				o.O_O__0o0ooO0..CheckedChanged -= value;
			}
			this.O.O_O__0o0ooO0. = A_0;
			o.O_O__0o0ooO0. = this.O.O_O__0o0ooO0.;
			if (o.O_O__0o0ooO0. != null)
			{
				o.O_O__0o0ooO0..CheckedChanged += value;
			}
		}

		// Token: 0x06003683 RID: 13955 RVA: 0x0017B60F File Offset: 0x0017980F
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.o.o0_Oo0__o.;
		}

		// Token: 0x06003684 RID: 13956 RVA: 0x0017B617 File Offset: 0x00179817
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.o.o0_Oo0__o. = A_0;
		}

		// Token: 0x06003685 RID: 13957 RVA: 0x0017B620 File Offset: 0x00179820
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O._oO0_0O_.;
		}

		// Token: 0x06003686 RID: 13958 RVA: 0x0017B628 File Offset: 0x00179828
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O._oO0_0O_. = A_0;
		}

		// Token: 0x06003687 RID: 13959 RVA: 0x0017B631 File Offset: 0x00179831
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.OOo_O.O__0OOO.;
		}

		// Token: 0x06003688 RID: 13960 RVA: 0x0017B63C File Offset: 0x0017983C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			EventHandler value = new EventHandler(this.OOoO0Ooo0__.O0.);
			C1ComboBox ooo_O.O__0OOO. = this.OOo_O.O__0OOO.;
			if (ooo_O.O__0OOO. != null)
			{
				ooo_O.O__0OOO..SelectedIndexChanged -= value;
			}
			this.OOo_O.O__0OOO. = A_0;
			ooo_O.O__0OOO. = this.OOo_O.O__0OOO.;
			if (ooo_O.O__0OOO. != null)
			{
				ooo_O.O__0OOO..SelectedIndexChanged += value;
			}
		}

		// Token: 0x06003689 RID: 13961 RVA: 0x0017B67F File Offset: 0x0017987F
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O._oO0_0O_.;
		}

		// Token: 0x0600368A RID: 13962 RVA: 0x0017B688 File Offset: 0x00179888
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O_0_o0_O__.0.);
			C1Button o._oO0_0O_. = this.O._oO0_0O_.;
			if (o._oO0_0O_. != null)
			{
				o._oO0_0O_..Click -= value;
			}
			this.O._oO0_0O_. = A_0;
			o._oO0_0O_. = this.O._oO0_0O_.;
			if (o._oO0_0O_. != null)
			{
				o._oO0_0O_..Click += value;
			}
		}

		// Token: 0x0600368B RID: 13963 RVA: 0x0017B6CB File Offset: 0x001798CB
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.O_0__00O.o.;
		}

		// Token: 0x0600368C RID: 13964 RVA: 0x0017B6D3 File Offset: 0x001798D3
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			this.O_0__00O.o. = A_0;
		}

		// Token: 0x0600368D RID: 13965 RVA: 0x0017B6DC File Offset: 0x001798DC
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.Ooo.O.;
		}

		// Token: 0x0600368E RID: 13966 RVA: 0x0017B6E4 File Offset: 0x001798E4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			this.Ooo.O. = A_0;
		}

		// Token: 0x0600368F RID: 13967 RVA: 0x0017B6ED File Offset: 0x001798ED
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.o.o0_0o.;
		}

		// Token: 0x06003690 RID: 13968 RVA: 0x0017B6F5 File Offset: 0x001798F5
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.o.o0_0o. = A_0;
		}

		// Token: 0x06003691 RID: 13969 RVA: 0x0017B6FE File Offset: 0x001798FE
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.Ooo.O.;
		}

		// Token: 0x06003692 RID: 13970 RVA: 0x0017B706 File Offset: 0x00179906
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.Ooo.O. = A_0;
		}

		// Token: 0x06003693 RID: 13971 RVA: 0x0017B70F File Offset: 0x0017990F
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O_0__00O.o.;
		}

		// Token: 0x06003694 RID: 13972 RVA: 0x0017B718 File Offset: 0x00179918
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O.o_OO.);
			C1Button o_0__00O.o. = this.O_0__00O.o.;
			if (o_0__00O.o. != null)
			{
				o_0__00O.o..Click -= value;
			}
			this.O_0__00O.o. = A_0;
			o_0__00O.o. = this.O_0__00O.o.;
			if (o_0__00O.o. != null)
			{
				o_0__00O.o..Click += value;
			}
		}

		// Token: 0x06003695 RID: 13973 RVA: 0x0017B75C File Offset: 0x0017995C
		public O__\u3002\u3002\u3000\u3000\u3002\u3002()
		{
			base.FormClosed += this.o00o_oOOo._0o0.;
			base.Load += this.oO.ooO00_oO0.;
			this.oOo_.o_oO0o. = -1;
			this.oOo_.o_oO0o. = new Dictionary<string, string>();
			this.O.O_oOO_.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
		}

		// Token: 0x06003696 RID: 13974 RVA: 0x0017B7C0 File Offset: 0x001799C0
		public void <<EMPTY_NAME>>(bool A_0)
		{
			if (A_0)
			{
				base.Size = new Size(base.Width, (int)Math.Round((double)(228f * SysInfo.ScreenDpiY / 96f)));
				this.o0Oo_0.O_o.().Visible = false;
			}
			else
			{
				base.Size = new Size(base.Width, 156);
			}
			try
			{
				foreach (object obj in base.Controls)
				{
					Control control = (Control)obj;
					if (control.Top > this.o00o_oOOo._0o0.().Top)
					{
						control.Visible = A_0;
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

		// Token: 0x06003697 RID: 13975 RVA: 0x0017B880 File Offset: 0x00179A80
		private void <<EMPTY_NAME>>()
		{
			if (!base.DesignMode)
			{
				this.o_.__Oo. = OO_00oOO.CurrentTable;
				this.ooO.0.().Items.Clear();
				this.oOo_.o_oO0o..Clear();
				int num = this.o_.__Oo..Cols.Count - 1;
				for (int i = 0; i <= num; i++)
				{
					string text = this.o_.__Oo..Cols[i].Caption;
					if (this.o_.__Oo..Cols.Contains(text) || this.oOo_.o_oO0o..ContainsKey(text))
					{
						text = this.o_.__Oo..Cols[i].Name;
					}
					this.ooO.0.().Items.Add(text);
					this.oOo_.o_oO0o..Add(text, this.o_.__Oo..Cols[i].Name);
					if (this.o_.__Oo..foxGrid.Col - 1 == i)
					{
						this.ooO.0.().SelectedIndex = this.ooO.0.().Items.Count - 1;
					}
				}
				if (this.ooO.0.().SelectedIndex < 0)
				{
					this.ooO.0.().SelectedIndex = 0;
				}
				this.Oo_O.OOOoo.().Items.Clear();
				try
				{
					foreach (string value in this.o_.__Oo..O__0_0.O0OO.)
					{
						this.Oo_O.OOOoo.().Items.Add(value);
					}
				}
				finally
				{
					List<string>.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
				if (this.Oo_O.OOOoo.().Items.Count > 0)
				{
					this.Oo_O.OOOoo.().SelectedIndex = 0;
				}
				this.O.oo_.().Items.Clear();
				try
				{
					foreach (string value2 in this.o_.__Oo..Oo._0o_OO_.)
					{
						this.O.oo_.().Items.Add(value2);
					}
				}
				finally
				{
					List<string>.Enumerator enumerator2;
					((IDisposable)enumerator2).Dispose();
				}
				this.oOo_.o_oO0o. = -1;
			}
		}

		// Token: 0x06003698 RID: 13976 RVA: 0x0017BAB4 File Offset: 0x00179CB4
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			OO_00oOO.CurrentTableChanged -= this.o00o_oOOo._0o0.;
			O__\u3002\u3002\u3000\u3000\u3002\u3002.oOo_.o_oO0o. = this.o00o_oOOo._0o0.().Checked;
			O__\u3002\u3002\u3000\u3000\u3002\u3002.oOoo0O0.00o0O. = this.O_0_o._Oo__o_o.().SelectedIndex;
			O__\u3002\u3002\u3000\u3000\u3002\u3002.OOo_O.O__0OOO. = this.ooo._0o_o0oo.().SelectedIndex;
			this.oOo_.o_oO0o. = -1;
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x06003699 RID: 13977 RVA: 0x0017BB1C File Offset: 0x00179D1C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			OO_00oOO.CurrentTableChanged += this.o00o_oOOo._0o0.;
			this.o00o_oOOo._0o0.();
			this.o00o_oOOo._0o0.().Checked = O__\u3002\u3002\u3000\u3000\u3002\u3002.oOo_.o_oO0o.;
			this.O_0_o._Oo__o_o.().SelectedIndex = O__\u3002\u3002\u3000\u3000\u3002\u3002.oOoo0O0.00o0O.;
			this.ooo._0o_o0oo.().SelectedIndex = O__\u3002\u3002\u3000\u3000\u3002\u3002.OOo_O.O__0OOO.;
		}

		// Token: 0x0600369A RID: 13978 RVA: 0x0017BB70 File Offset: 0x00179D70
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.O00._o0Oo0Oo.(true);
			this.Text = "替换";
		}

		// Token: 0x0600369B RID: 13979 RVA: 0x0017BB84 File Offset: 0x00179D84
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (Operators.CompareString(this.Oo_O.OOOoo.().Text, "", true) > 0 && (this.o_.__Oo..O__0_0.O0OO..Count <= 0 || Operators.CompareString(this.o_.__Oo..O__0_0.O0OO.[0], this.Oo_O.OOOoo.().Text, true) != 0))
			{
				this.o_.__Oo..O__0_0.O0OO..Remove(this.Oo_O.OOOoo.().Text);
				this.o_.__Oo..O__0_0.O0OO..Insert(0, this.Oo_O.OOOoo.().Text);
				this.Oo_O.OOOoo.().Items.Clear();
				try
				{
					foreach (string value in this.o_.__Oo..O__0_0.O0OO.)
					{
						this.Oo_O.OOOoo.().Items.Add(value);
					}
				}
				finally
				{
					List<string>.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
			}
			int num = this.o00o_oOOo._0o0.(this.o_.__Oo..foxGrid.Row + 1, this.o_.__Oo..foxGrid.Rows.Count - 1);
			if (num == -1)
			{
				num = this.o00o_oOOo._0o0.(this.o_.__Oo..foxGrid.Rows.Fixed, this.o_.__Oo..foxGrid.Row - 1);
			}
			if (num > -1)
			{
				this.o_.__Oo..foxGrid.Row = num;
			}
			else
			{
				MessageBox.Show("没有找到符合条件的行！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
			this.oOo_.o_oO0o. = num;
		}

		// Token: 0x0600369C RID: 13980 RVA: 0x0017BD1C File Offset: 0x00179F1C
		private int <<EMPTY_NAME>>(int A_0, int A_1)
		{
			int num;
			int result;
			int num5;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				string text = this.Oo_O.OOOoo.().Text;
				IL_16:
				num2 = 3;
				int col = this.o_.__Oo..foxGrid.Cols.IndexOf(this.oOo_.o_oO0o.[this.ooO.0.().Text]);
				IL_45:
				num2 = 4;
				int num3 = -1;
				IL_4A:
				num2 = 5;
				O__\u3002\u3002\u3000\u3000\u3002\u3002.oOo_.o_oO0o. = this.o00o_oOOo._0o0.().Checked;
				IL_5C:
				num2 = 6;
				O__\u3002\u3002\u3000\u3000\u3002\u3002.oOoo0O0.00o0O. = this.O_0_o._Oo__o_o.().SelectedIndex;
				IL_6E:
				num2 = 7;
				for (int i = A_0; i <= A_1; i++)
				{
					IL_7B:
					num2 = 8;
					if (this.o_.__Oo..foxGrid.Rows[i].DataIndex != -1)
					{
						IL_9F:
						num2 = 10;
						if (Operators.CompareString(text, "", true) == 0 && this.o_.__Oo..foxGrid.GetData(i, col) == DBNull.Value)
						{
							IL_CC:
							num2 = 11;
							num3 = i;
							break;
						}
						IL_D8:
						num2 = 13;
						string text2 = this.o_.__Oo..foxGrid.GetData(i, col).ToString();
						IL_F6:
						num2 = 14;
						switch (O__\u3002\u3002\u3000\u3000\u3002\u3002.oOoo0O0.00o0O.)
						{
						case 0:
							IL_11C:
							num2 = 16;
							if (string.Compare(text2, text, !O__\u3002\u3002\u3000\u3000\u3002\u3002.oOo_.o_oO0o.) == 0)
							{
								IL_135:
								num2 = 17;
								num3 = i;
								goto IL_248;
							}
							break;
						case 1:
							IL_141:
							num2 = 20;
							if (Operators.CompareString(text, "", true) == 0)
							{
								goto IL_248;
							}
							IL_156:
							num2 = 23;
							if (O__\u3002\u3002\u3000\u3000\u3002\u3002.oOo_.o_oO0o.)
							{
								IL_160:
								num2 = 24;
								if (text2.StartsWith(text))
								{
									IL_171:
									num2 = 25;
									num3 = i;
									goto IL_248;
								}
							}
							else
							{
								IL_17D:
								num2 = 28;
								if (text2.StartsWith(text, StringComparison.CurrentCultureIgnoreCase))
								{
									IL_18F:
									num2 = 29;
									num3 = i;
									goto IL_248;
								}
							}
							break;
						case 2:
							IL_19B:
							num2 = 32;
							if (Operators.CompareString(text, "", true) == 0)
							{
								goto IL_248;
							}
							IL_1B0:
							num2 = 35;
							if (O__\u3002\u3002\u3000\u3000\u3002\u3002.oOo_.o_oO0o.)
							{
								IL_1BA:
								num2 = 36;
								if (text2.EndsWith(text))
								{
									IL_1C8:
									num2 = 37;
									num3 = i;
									goto IL_248;
								}
							}
							else
							{
								IL_1D1:
								num2 = 40;
								if (text2.EndsWith(text, StringComparison.CurrentCultureIgnoreCase))
								{
									IL_1E0:
									num2 = 41;
									num3 = i;
									goto IL_248;
								}
							}
							break;
						case 3:
							IL_1E9:
							num2 = 44;
							if (Operators.CompareString(text, "", true) == 0)
							{
								goto IL_248;
							}
							IL_1FB:
							num2 = 47;
							if (O__\u3002\u3002\u3000\u3000\u3002\u3002.oOo_.o_oO0o.)
							{
								IL_205:
								num2 = 48;
								if (text2.IndexOf(text) >= 0)
								{
									IL_214:
									num2 = 49;
									num3 = i;
									goto IL_248;
								}
							}
							else
							{
								IL_21D:
								num2 = 52;
								if (text2.IndexOf(text, StringComparison.CurrentCultureIgnoreCase) >= 0)
								{
									IL_22D:
									num2 = 53;
									num3 = i;
									goto IL_248;
								}
							}
							break;
						}
					}
					IL_236:
					num2 = 56;
				}
				IL_248:
				num2 = 57;
				this.o_.__Oo..foxGrid.Col = col;
				IL_25D:
				num2 = 58;
				result = num3;
				IL_263:
				goto IL_3A1;
				IL_268:
				int num4 = num5 + 1;
				num5 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num4);
				IL_362:
				goto IL_396;
				IL_364:
				num5 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_374:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num5 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_364;
			}
			IL_396:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_3A1:
			if (num5 != 0)
			{
				ProjectData.ClearProjectError();
			}
			return result;
		}

		// Token: 0x0600369D RID: 13981 RVA: 0x0017C0F0 File Offset: 0x0017A2F0
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.oOo_.o_oO0o. = -1;
		}

		// Token: 0x0600369E RID: 13982 RVA: 0x0017C0F9 File Offset: 0x0017A2F9
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.oOo_.o_oO0o. = -1;
		}

		// Token: 0x0600369F RID: 13983 RVA: 0x0017C102 File Offset: 0x0017A302
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.oOo_.o_oO0o. = -1;
		}

		// Token: 0x060036A0 RID: 13984 RVA: 0x0017C10B File Offset: 0x0017A30B
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.oOo_.o_oO0o. = -1;
		}

		// Token: 0x060036A1 RID: 13985 RVA: 0x0017C114 File Offset: 0x0017A314
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.oOo_.o_oO0o. == this.o_.__Oo..foxGrid.Row)
			{
				this.OO0.__0o.(null);
			}
			this.O.oo_.().PerformClick();
		}

		// Token: 0x060036A2 RID: 13986 RVA: 0x0017C144 File Offset: 0x0017A344
		private bool <<EMPTY_NAME>>(o0O A_0 = null)
		{
			O__\u3002\u3002\u3000\u3000\u3002\u3002.OOo_O.O__0OOO. = this.ooo._0o_o0oo.().SelectedIndex;
			if (Operators.CompareString(this.O.oo_.().Text, "", true) > 0 && (this.o_.__Oo..Oo._0o_OO_..Count <= 0 || Operators.CompareString(this.o_.__Oo..Oo._0o_OO_.[0], this.O.oo_.().Text, true) != 0))
			{
				this.o_.__Oo..Oo._0o_OO_..Remove(this.O.oo_.().Text);
				this.o_.__Oo..Oo._0o_OO_..Insert(0, this.O.oo_.().Text);
				this.O.oo_.().Items.Clear();
				try
				{
					foreach (string value in this.o_.__Oo..Oo._0o_OO_.)
					{
						this.O.oo_.().Items.Add(value);
					}
				}
				finally
				{
					List<string>.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
			}
			int num = this.o_.__Oo..foxGrid.Cols.IndexOf(this.oOo_.o_oO0o.[this.ooO.0.().Text]);
			bool result;
			if (this.oOo_.o_oO0o. == -1 || this.o_.__Oo..foxGrid.Rows[this.oOo_.o_oO0o.].DataIndex == -1)
			{
				result = false;
			}
			else if (!this.o_.__Oo..foxGrid.O__.0.(this.oOo_.o_oO0o., num))
			{
				result = false;
			}
			else
			{
				if (A_0 == null)
				{
					this.o_.__Oo..O00O00oO.Oo0..oOoo0oOOo_._Oo.(new Oo_0OoOoO(this.o_.__Oo., this.o_.__Oo..View.O_.o_oOo_O.(this.o_.__Oo..foxGrid.Rows[this.oOo_.o_oO0o.].DataIndex).Row, this.o_.__Oo..foxGrid.Cols[num].Name));
				}
				else
				{
					A_0.o_oooO.0O___.(this.o_.__Oo..View.O_.o_oOo_O.(this.o_.__Oo..foxGrid.Rows[this.oOo_.o_oO0o.].DataIndex).Row);
				}
				DataRow row = ((DataRowView)this.o_.__Oo..foxGrid.Rows[this.oOo_.o_oO0o.].DataSource).Row;
				DataColumn column = row.Table.Columns[this.o_.__Oo..foxGrid.Cols[num].Name];
				try
				{
					if (O__\u3002\u3002\u3000\u3000\u3002\u3002.OOo_O.O__0OOO. == 0)
					{
						row[column] = this.O.oo_.().Text;
					}
					else
					{
						string text = this.o_.__Oo..foxGrid[this.oOo_.o_oO0o., num].ToString();
						string text2 = this.Oo_O.OOOoo.().Text;
						string text3 = this.O.oo_.().Text;
						switch (this.O_0_o._Oo__o_o.().SelectedIndex)
						{
						case 0:
							row[column] = text3;
							break;
						case 1:
							row[column] = text3 + text.Substring(text2.Length);
							break;
						case 2:
							row[column] = text.Substring(0, text.Length - text2.Length) + text3;
							break;
						case 3:
							row[column] = text.Replace(text2, text3);
							break;
						}
					}
				}
				catch (Exception a_)
				{
					O0_0_O__.o0OOo__._o.(a_, "");
					A_0.o0o_O00.OOO00.();
					return false;
				}
				this.o_.__Oo..foxGrid.o_0OoO.OO0Oo0O.(this.oOo_.o_oO0o., num, null);
				result = true;
			}
			return result;
		}

		// Token: 0x060036A3 RID: 13987 RVA: 0x0017C504 File Offset: 0x0017A704
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			o0O o0O = new o0O(this.o_.__Oo., this.oOo_.o_oO0o.[this.ooO.0.().Text]);
			this.oOo_.o_oO0o. = this.o00o_oOOo._0o0.(this.o_.__Oo..foxGrid.Rows.Fixed, this.o_.__Oo..foxGrid.Rows.Count - 1);
			int num;
			while (this.oOo_.o_oO0o. > -1)
			{
				if (!this.OO0.__0o.(o0O))
				{
					return;
				}
				num++;
				this.oOo_.o_oO0o. = this.o00o_oOOo._0o0.(this.oOo_.o_oO0o. + 1, this.o_.__Oo..foxGrid.Rows.Count - 1);
			}
			if (o0O.o_oooO.0O___.() > 0)
			{
				this.o_.__Oo..O00O00oO.Oo0..oOoo0oOOo_._Oo.(o0O);
			}
			MessageBox.Show("总共替换" + Conversions.ToString(num) + "处！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}

		// Token: 0x0400161C RID: 5660
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x0400161D RID: 5661
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x0400161E RID: 5662
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x0400161F RID: 5663
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001620 RID: 5664
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001621 RID: 5665
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x04001622 RID: 5666
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x04001623 RID: 5667
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001624 RID: 5668
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001625 RID: 5669
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x04001626 RID: 5670
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001627 RID: 5671
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x04001628 RID: 5672
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x04001629 RID: 5673
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x0400162A RID: 5674
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x0400162B RID: 5675
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400162C RID: 5676
		private Table <<EMPTY_NAME>>;

		// Token: 0x0400162D RID: 5677
		private int <<EMPTY_NAME>>;

		// Token: 0x0400162E RID: 5678
		private static int <<EMPTY_NAME>> = 0;

		// Token: 0x0400162F RID: 5679
		private static int <<EMPTY_NAME>> = 0;

		// Token: 0x04001630 RID: 5680
		private static bool <<EMPTY_NAME>> = true;

		// Token: 0x04001631 RID: 5681
		private Dictionary<string, string> <<EMPTY_NAME>>;
	}
}
