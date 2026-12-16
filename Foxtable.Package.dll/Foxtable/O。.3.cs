using System;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Command;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000348 RID: 840
	[DesignerGenerated]
	internal partial class O\u3002\u3000 : Form
	{
		// Token: 0x06003318 RID: 13080 RVA: 0x0014E6D8 File Offset: 0x0014C8D8
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.O._00o_. != null)
				{
					this.O._00o_..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x06003319 RID: 13081 RVA: 0x0014E718 File Offset: 0x0014C918
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.OO0.O0.(new Label());
			this.OO0.O0.(new C1ComboBox());
			this.oo.Oo0.(new C1CheckBox());
			this.o0._00o_.(new C1Button());
			this.o0OO_O.0o0.(new C1Button());
			this.o0._00o_.(new C1CheckBox());
			this.O_oooO_OO.0O.(new C1CheckBox());
			this.o_0o._0O0_o.(new C1CheckBox());
			this.o0OO_O.0o0.(new C1CheckBox());
			base.SuspendLayout();
			this.o0._00o_.().AutoSize = true;
			this.o0._00o_.().Location = new Point(24, 27);
			this.o0._00o_.().Name = "Label1";
			this.o0._00o_.().Size = new Size(59, 12);
			this.o0._00o_.().TabIndex = 0;
			this.o0._00o_.().Text = "停靠位置:";
			this.o0._00o_.().DropDownStyle = DropDownStyle.DropDownList;
			this.o0._00o_.().Items.AddRange(new object[]
			{
				"靠左",
				"靠右",
				"靠底",
				"靠上"
			});
			this.o0._00o_.().Location = new Point(89, 24);
			this.o0._00o_.().Name = "cmbDockArea";
			this.o0._00o_.().Size = new Size(121, 20);
			this.o0._00o_.().TabIndex = 0;
			this.o_0o._0O0_o.().AutoSize = true;
			this.o_0o._0O0_o.().Location = new Point(64, 61);
			this.o_0o._0O0_o.().Name = "chkTitle";
			this.o_0o._0O0_o.().Size = new Size(72, 16);
			this.o_0o._0O0_o.().TabIndex = 1;
			this.o_0o._0O0_o.().Text = "独立停靠";
			this.o_0o._0O0_o.().UseVisualStyleBackColor = true;
			this.ooOOO.0.().DialogResult = DialogResult.OK;
			this.ooOOO.0.().Location = new Point(68, 141);
			this.ooOOO.0.().Name = "Button1";
			this.ooOOO.0.().Size = new Size(75, 23);
			this.ooOOO.0.().TabIndex = 5;
			this.ooOOO.0.().Text = "确定";
			this.ooOOO.0.().UseVisualStyleBackColor = true;
			this.oOoO0Oo_O0o.o.().DialogResult = DialogResult.Cancel;
			this.oOoO0Oo_O0o.o.().Location = new Point(149, 141);
			this.oOoO0Oo_O0o.o.().Name = "Button2";
			this.oOoO0Oo_O0o.o.().Size = new Size(75, 23);
			this.oOoO0Oo_O0o.o.().TabIndex = 6;
			this.oOoO0Oo_O0o.o.().Text = "取消";
			this.oOoO0Oo_O0o.o.().UseVisualStyleBackColor = true;
			this.o_o.0__o_OoO.().AutoSize = true;
			this.o_o.0__o_OoO.().Location = new Point(64, 84);
			this.o_o.0__o_OoO.().Name = "chkAutoOpen";
			this.o_o.0__o_OoO.().Size = new Size(72, 16);
			this.o_o.0__o_OoO.().TabIndex = 2;
			this.o_o.0__o_OoO.().Text = "自动打开";
			this.o_o.0__o_OoO.().UseVisualStyleBackColor = true;
			this.ooOOO.0.().AutoSize = true;
			this.ooOOO.0.().Location = new Point(64, 107);
			this.ooOOO.0.().Name = "chkAutoHide";
			this.ooOOO.0.().Size = new Size(72, 16);
			this.ooOOO.0.().TabIndex = 2;
			this.ooOOO.0.().Text = "自动隐藏";
			this.ooOOO.0.().UseVisualStyleBackColor = true;
			this.oOoO0Oo_O0o.o.().AutoSize = true;
			this.oOoO0Oo_O0o.o.().Location = new Point(143, 84);
			this.oOoO0Oo_O0o.o.().Name = "chkShowCaption";
			this.oOoO0Oo_O0o.o.().Size = new Size(72, 16);
			this.oOoO0Oo_O0o.o.().TabIndex = 3;
			this.oOoO0Oo_O0o.o.().Text = "显示标题";
			this.oOoO0Oo_O0o.o.().UseVisualStyleBackColor = true;
			this.Ooo0.o_o__0.().AutoSize = true;
			this.Ooo0.o_o__0.().Location = new Point(143, 107);
			this.Ooo0.o_o__0.().Name = "chkAllowClose";
			this.Ooo0.o_o__0.().Size = new Size(72, 16);
			this.Ooo0.o_o__0.().TabIndex = 4;
			this.Ooo0.o_o__0.().Text = "允许关闭";
			this.Ooo0.o_o__0.().UseVisualStyleBackColor = true;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(293, 176);
			base.Controls.Add(this.Ooo0.o_o__0.());
			base.Controls.Add(this.oOoO0Oo_O0o.o.());
			base.Controls.Add(this.ooOOO.0.());
			base.Controls.Add(this.o_o.0__o_OoO.());
			base.Controls.Add(this.oOoO0Oo_O0o.o.());
			base.Controls.Add(this.ooOOO.0.());
			base.Controls.Add(this.o_0o._0O0_o.());
			base.Controls.Add(this.o0._00o_.());
			base.Controls.Add(this.o0._00o_.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "O0..oo..";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "停靠设置";
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x0600331A RID: 13082 RVA: 0x0014EC8E File Offset: 0x0014CE8E
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O._00o_.;
		}

		// Token: 0x0600331B RID: 13083 RVA: 0x0014EC96 File Offset: 0x0014CE96
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O._00o_. = A_0;
		}

		// Token: 0x0600331C RID: 13084 RVA: 0x0014EC9F File Offset: 0x0014CE9F
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.O._00o_.;
		}

		// Token: 0x0600331D RID: 13085 RVA: 0x0014ECA7 File Offset: 0x0014CEA7
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			this.O._00o_. = A_0;
		}

		// Token: 0x0600331E RID: 13086 RVA: 0x0014ECB0 File Offset: 0x0014CEB0
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.OO0.O0.;
		}

		// Token: 0x0600331F RID: 13087 RVA: 0x0014ECB8 File Offset: 0x0014CEB8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			this.OO0.O0. = A_0;
		}

		// Token: 0x06003320 RID: 13088 RVA: 0x0014ECC1 File Offset: 0x0014CEC1
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.OO0.O0.;
		}

		// Token: 0x06003321 RID: 13089 RVA: 0x0014ECCC File Offset: 0x0014CECC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.ooOOO.0.);
			C1Button oo0.O0. = this.OO0.O0.;
			if (oo0.O0. != null)
			{
				oo0.O0..Click -= value;
			}
			this.OO0.O0. = A_0;
			oo0.O0. = this.OO0.O0.;
			if (oo0.O0. != null)
			{
				oo0.O0..Click += value;
			}
		}

		// Token: 0x06003322 RID: 13090 RVA: 0x0014ED0F File Offset: 0x0014CF0F
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.ooOo.0.;
		}

		// Token: 0x06003323 RID: 13091 RVA: 0x0014ED17 File Offset: 0x0014CF17
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.ooOo.0. = A_0;
		}

		// Token: 0x06003324 RID: 13092 RVA: 0x0014ED20 File Offset: 0x0014CF20
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.ooOo.0.;
		}

		// Token: 0x06003325 RID: 13093 RVA: 0x0014ED28 File Offset: 0x0014CF28
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			this.ooOo.0. = A_0;
		}

		// Token: 0x06003326 RID: 13094 RVA: 0x0014ED31 File Offset: 0x0014CF31
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.Oo_oO0__.o.;
		}

		// Token: 0x06003327 RID: 13095 RVA: 0x0014ED39 File Offset: 0x0014CF39
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			this.Oo_oO0__.o. = A_0;
		}

		// Token: 0x06003328 RID: 13096 RVA: 0x0014ED42 File Offset: 0x0014CF42
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.O.O0_0oO0o0o_0.;
		}

		// Token: 0x06003329 RID: 13097 RVA: 0x0014ED4A File Offset: 0x0014CF4A
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			this.O.O0_0oO0o0o_0. = A_0;
		}

		// Token: 0x0600332A RID: 13098 RVA: 0x0014ED53 File Offset: 0x0014CF53
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.oo.Oo0.;
		}

		// Token: 0x0600332B RID: 13099 RVA: 0x0014ED5B File Offset: 0x0014CF5B
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			this.oo.Oo0. = A_0;
		}

		// Token: 0x0600332C RID: 13100 RVA: 0x0014ED64 File Offset: 0x0014CF64
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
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
				O0_0_oO0 o0_0_oO;
				switch (this.O._00o_.._frdDockArea)
				{
				case DockAreaEnum.右:
					IL_61:
					num2 = 7;
					this.o0._00o_.().SelectedIndex = 1;
					IL_6F:
					num2 = 8;
					o0_0_oO = ((ooOOoOoOo_O)Main.O0.oOO00..oO00_.O.().SelectedTab).O0.0OO0_00o__.();
					break;
				case DockAreaEnum.底:
					IL_8D:
					num2 = 10;
					this.o0._00o_.().SelectedIndex = 2;
					IL_9C:
					num2 = 11;
					o0_0_oO = ((ooOOoOoOo_O)Main.O0.oOO00..oO00_.O.().SelectedTab).OOoo_O0__.00O.();
					break;
				case DockAreaEnum.左:
					IL_32:
					num2 = 4;
					this.o0._00o_.().SelectedIndex = 0;
					IL_40:
					num2 = 5;
					o0_0_oO = ((ooOOoOoOo_O)Main.O0.oOO00..oO00_.O.().SelectedTab).O.oo.();
					break;
				case DockAreaEnum.上:
					IL_BB:
					num2 = 13;
					this.o0._00o_.().SelectedIndex = 3;
					IL_CA:
					num2 = 14;
					o0_0_oO = ((ooOOoOoOo_O)Main.O0.oOO00..oO00_.O.().SelectedTab).O.o0ooo_0_oo_.();
					break;
				default:
					goto IL_1CD;
				}
				IL_E7:
				num2 = 18;
				IEnumerator enumerator = o0_0_oO.Controls.GetEnumerator();
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					Control control = (Control)obj;
					IL_107:
					num2 = 19;
					if (control is C1DockingTab)
					{
						IL_113:
						num2 = 20;
						((C1DockingTab)control).AutoHiding = false;
					}
					IL_123:
					num2 = 21;
				}
				IL_12F:
				num2 = 22;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
				IL_147:
				num2 = 23;
				o0_0_oO.Refresh();
				IL_150:
				num2 = 24;
				this.o_0o._0O0_o.().Checked = this.O._00o_.._frdDockTitle;
				IL_169:
				num2 = 25;
				this.o_o.0__o_OoO.().Checked = this.O._00o_.._frdAutoOpen;
				IL_182:
				num2 = 26;
				this.ooOOO.0.().Checked = this.O._00o_.._frdAutoHide;
				IL_19B:
				num2 = 27;
				this.oOoO0Oo_O0o.o.().Checked = this.O._00o_.._frdShowCaption;
				IL_1B4:
				num2 = 28;
				this.Ooo0.o_o__0.().Checked = this.O._00o_.._frdAllowClose;
				IL_1CD:
				goto IL_293;
				IL_1D2:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_254:
				goto IL_288;
				IL_256:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_266:;
			}
			catch when (endfilter(obj2 is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj3;
				goto IL_256;
			}
			IL_288:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_293:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x0600332D RID: 13101 RVA: 0x0014F028 File Offset: 0x0014D228
		public O\u3002\u3000(Table A_0)
		{
			base.Load += this.Ooo0.o_o__0.;
			base.MenuStart += this.oOoO0Oo_O0o.o.;
			this.o0._00o_.();
			this.O._00o_. = A_0;
			this.Text = this.Text + " - " + A_0.Name;
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
		}

		// Token: 0x0600332E RID: 13102 RVA: 0x0014F0A0 File Offset: 0x0014D2A0
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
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
				switch (this.o0._00o_.().SelectedIndex)
				{
				case 0:
					IL_2D:
					num2 = 4;
					this.O._00o_.._frdDockArea = DockAreaEnum.左;
					break;
				case 1:
					IL_3D:
					num2 = 6;
					this.O._00o_.._frdDockArea = DockAreaEnum.右;
					break;
				case 2:
					IL_4D:
					num2 = 8;
					this.O._00o_.._frdDockArea = DockAreaEnum.底;
					break;
				case 3:
					IL_5D:
					num2 = 10;
					this.O._00o_.._frdDockArea = DockAreaEnum.上;
					break;
				}
				IL_6C:
				num2 = 12;
				this.O._00o_.._frdDockTitle = this.o_0o._0O0_o.().Checked;
				IL_85:
				num2 = 13;
				this.O._00o_.._frdAutoOpen = this.o_o.0__o_OoO.().Checked;
				IL_9E:
				num2 = 14;
				this.O._00o_.._frdAutoHide = this.ooOOO.0.().Checked;
				IL_B7:
				num2 = 15;
				this.O._00o_.._frdShowCaption = this.oOoO0Oo_O0o.o.().Checked;
				IL_D0:
				num2 = 16;
				this.O._00o_.._frdAllowClose = this.Ooo0.o_o__0.().Checked;
				IL_E9:
				num2 = 17;
				this.O._00o_..NeedSaveSetting = true;
				IL_F8:
				num2 = 18;
				this.O._00o_..O_000.o0_0_0O_.();
				IL_106:
				num2 = 19;
				OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O.__o__oOo.()], true);
				IL_123:
				num2 = 20;
				ShareLibriay.LockWindowUpdate(OO_00oOO.BaseMainForm.Handle);
				IL_136:
				num2 = 21;
				OO_00oOO.BaseMainForm.SuspendLayout();
				IL_143:
				num2 = 22;
				this.O._00o_..Visible = false;
				IL_152:
				num2 = 23;
				this.O._00o_..Visible = true;
				IL_161:
				num2 = 24;
				OO_00oOO.BaseMainForm.ResumeLayout();
				IL_16E:
				num2 = 25;
				ShareLibriay.LockWindowUpdate(IntPtr.Zero);
				IL_17C:
				goto IL_236;
				IL_181:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_1F7:
				goto IL_22B;
				IL_1F9:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_209:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_1F9;
			}
			IL_22B:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_236:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x0600332F RID: 13103 RVA: 0x0014F308 File Offset: 0x0014D508
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x040014A9 RID: 5289
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x040014AA RID: 5290
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040014AB RID: 5291
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x040014AC RID: 5292
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x040014AD RID: 5293
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040014AE RID: 5294
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040014AF RID: 5295
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x040014B0 RID: 5296
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x040014B1 RID: 5297
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x040014B2 RID: 5298
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x040014B3 RID: 5299
		private Table <<EMPTY_NAME>>;
	}
}
