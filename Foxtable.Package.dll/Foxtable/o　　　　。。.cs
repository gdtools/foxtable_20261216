using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Foxtable.Syscmd;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000355 RID: 853
	[DesignerGenerated]
	internal partial class o\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3000\u3000 : Form
	{
		// Token: 0x06003413 RID: 13331 RVA: 0x00157014 File Offset: 0x00155214
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.O.o_OO. != null)
				{
					this.O.o_OO..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x06003414 RID: 13332 RVA: 0x00157054 File Offset: 0x00155254
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.oo._0O.(new Label());
			this.oo._0O.(new C1TextBox());
			this.o_o__.O.(new C1Button());
			this.oo_0o_o0_.o00.(new C1Button());
			this.oo._0O.(new C1ComboBox());
			base.SuspendLayout();
			this.o_o__.O.().AutoSize = true;
			this.o_o__.O.().Location = new Point(17, 16);
			this.o_o__.O.().Margin = new Padding(4, 0, 4, 0);
			this.o_o__.O.().Name = "Label1";
			this.o_o__.O.().Size = new Size(55, 15);
			this.o_o__.O.().TabIndex = 0;
			this.o_o__.O.().Text = "Label1";
			this.o_o__.O.().Location = new Point(157, 46);
			this.o_o__.O.().Margin = new Padding(4);
			this.o_o__.O.().Name = "TextBox1";
			this.o_o__.O.().Size = new Size(274, 25);
			this.o_o__.O.().TabIndex = 0;
			this.oOo0ooO_.o_o.().Location = new Point(113, 102);
			this.oOo0ooO_.o_o.().Margin = new Padding(4);
			this.oOo0ooO_.o_o.().Name = "Button1";
			this.oOo0ooO_.o_o.().Size = new Size(100, 29);
			this.oOo0ooO_.o_o.().TabIndex = 1;
			this.oOo0ooO_.o_o.().Text = "确定";
			this.oOo0ooO_.o_o.().UseVisualStyleBackColor = true;
			this.o_o__.O.().DialogResult = DialogResult.Cancel;
			this.o_o__.O.().Location = new Point(235, 102);
			this.o_o__.O.().Margin = new Padding(4);
			this.o_o__.O.().Name = "Button2";
			this.o_o__.O.().Size = new Size(100, 29);
			this.o_o__.O.().TabIndex = 2;
			this.o_o__.O.().Text = "取消";
			this.o_o__.O.().UseVisualStyleBackColor = true;
			this.o_o__.O.().DropDownStyle = DropDownStyle.DropDownList;
			this.o_o__.O.().Location = new Point(20, 47);
			this.o_o__.O.().Name = "ComboBox1";
			this.o_o__.O.().Size = new Size(130, 23);
			this.o_o__.O.().TabIndex = 3;
			base.AcceptButton = this.oOo0ooO_.o_o.();
			base.AutoScaleDimensions = new SizeF(8f, 15f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.CancelButton = this.o_o__.O.();
			base.ClientSize = new Size(448, 159);
			base.Controls.Add(this.o_o__.O.());
			base.Controls.Add(this.o_o__.O.());
			base.Controls.Add(this.oOo0ooO_.o_o.());
			base.Controls.Add(this.o_o__.O.());
			base.Controls.Add(this.o_o__.O.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.Margin = new Padding(4);
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "O.0.l.I.";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "文本筛选";
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x06003415 RID: 13333 RVA: 0x001573A8 File Offset: 0x001555A8
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.oo._0O.;
		}

		// Token: 0x06003416 RID: 13334 RVA: 0x001573B0 File Offset: 0x001555B0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.oo._0O. = A_0;
		}

		// Token: 0x06003417 RID: 13335 RVA: 0x001573B9 File Offset: 0x001555B9
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.oo._0O.;
		}

		// Token: 0x06003418 RID: 13336 RVA: 0x001573C1 File Offset: 0x001555C1
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.oo._0O. = A_0;
		}

		// Token: 0x06003419 RID: 13337 RVA: 0x001573CA File Offset: 0x001555CA
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oo._0O.;
		}

		// Token: 0x0600341A RID: 13338 RVA: 0x001573D4 File Offset: 0x001555D4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.OO.o_0O.);
			C1Button c1Button = this.oo._0O.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.oo._0O. = A_0;
			c1Button = this.oo._0O.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x0600341B RID: 13339 RVA: 0x00157417 File Offset: 0x00155617
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oo_0o_o0_.o00.;
		}

		// Token: 0x0600341C RID: 13340 RVA: 0x0015741F File Offset: 0x0015561F
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.oo_0o_o0_.o00. = A_0;
		}

		// Token: 0x0600341D RID: 13341 RVA: 0x00157428 File Offset: 0x00155628
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.oo._0O.;
		}

		// Token: 0x0600341E RID: 13342 RVA: 0x00157430 File Offset: 0x00155630
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			EventHandler value = new EventHandler(this.o_o__.O.);
			C1ComboBox c1ComboBox = this.oo._0O.;
			if (c1ComboBox != null)
			{
				c1ComboBox.SelectedIndexChanged -= value;
			}
			this.oo._0O. = A_0;
			c1ComboBox = this.oo._0O.;
			if (c1ComboBox != null)
			{
				c1ComboBox.SelectedIndexChanged += value;
			}
		}

		// Token: 0x0600341F RID: 13343 RVA: 0x00157474 File Offset: 0x00155674
		public o\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3000\u3000(Table A_0, Col A_1, o\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3000\u3000.FilterModeEnum A_2)
		{
			base.FormClosed += this.o_o__.O.;
			this.o_o__.O.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
			this.O.o_OO. = A_0;
			this.oo._0O. = A_1;
			this.O.o_OO. = A_2;
			this.o_o__.O.().Text = A_1.Name + ":";
			this.o_o__.O.().Items.AddRange(Enum.GetNames(typeof(o\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3000\u3000.FilterModeEnum)));
			this.o_o__.O.().MaxDropDownItems = this.o_o__.O.().Items.Count;
			this.o_o__.O.().SelectedIndex = (int)this.O.o_OO.;
		}

		// Token: 0x06003420 RID: 13344 RVA: 0x00157530 File Offset: 0x00155730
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
				bool flag = OooOOoOOo.Oo._oOo0Oo__oo.(this.O.o_OO.);
				IL_15:
				num2 = 3;
				if (!flag)
				{
					goto IL_36;
				}
				IL_1A:
				num2 = 4;
				string text = OooOOoOOo.O0Oo.o_0.(this.oo._0O..Name, this.O.o_OO.);
				goto IL_54;
				IL_36:
				num2 = 6;
				text = "[" + this.oo._0O..Name + "]";
				IL_54:
				num2 = 7;
				string text2 = this.o_o__.O.().Text;
				IL_63:
				num2 = 8;
				if (Operators.CompareString(text2, "", true) == 0)
				{
					goto IL_373;
				}
				IL_77:
				num2 = 10;
				if (this.O.o_OO. == o\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3000\u3000.FilterModeEnum.等于 || this.O.o_OO. == o\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3000\u3000.FilterModeEnum.不等于 || this.O.o_OO. == o\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3000\u3000.FilterModeEnum.类似 || this.O.o_OO. == o\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3000\u3000.FilterModeEnum.不类似)
				{
					goto IL_17B;
				}
				IL_A9:
				num2 = 12;
				string text3 = "";
				IL_B3:
				num2 = 13;
				foreach (char value in text2)
				{
					IL_CA:
					num2 = 14;
					if (Operators.CompareString(Conversions.ToString(value), "[", true) == 0)
					{
						IL_E1:
						num2 = 15;
						text3 += "[[]";
					}
					else
					{
						IL_F4:
						num2 = 17;
						if (Operators.CompareString(Conversions.ToString(value), "]", true) == 0)
						{
							IL_10B:
							num2 = 18;
							text3 += "[]]";
						}
						else
						{
							IL_11E:
							num2 = 20;
							text3 += Conversions.ToString(value);
						}
					}
					IL_131:
					num2 = 21;
				}
				IL_148:
				num2 = 22;
				text2 = text3;
				IL_14F:
				num2 = 23;
				text2 = text2.Replace("%", "[%]");
				IL_165:
				num2 = 24;
				text2 = text2.Replace("*", "[*]");
				IL_17B:
				num2 = 25;
				switch (this.O.o_OO.)
				{
				case o\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3000\u3000.FilterModeEnum.等于:
					IL_1BA:
					num2 = 27;
					text = text + " = '" + text2 + "'";
					break;
				case o\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3000\u3000.FilterModeEnum.包含:
					IL_213:
					num2 = 31;
					text = text + " Like '%" + text2 + "%'";
					break;
				case o\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3000\u3000.FilterModeEnum.类似:
					IL_30C:
					num2 = 43;
					text = text + " Like '" + text2 + "'";
					break;
				case o\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3000\u3000.FilterModeEnum.开头是:
					IL_230:
					num2 = 33;
					text = text + " Like '" + text2 + "%'";
					break;
				case o\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3000\u3000.FilterModeEnum.结尾是:
					IL_24D:
					num2 = 35;
					text = text + " Like '%" + text2 + "'";
					break;
				case o\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3000\u3000.FilterModeEnum.不等于:
					IL_1D7:
					num2 = 29;
					text = string.Concat(new string[]
					{
						text,
						" <> '",
						text2,
						"' Or ",
						text,
						" Is Null"
					});
					break;
				case o\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3000\u3000.FilterModeEnum.不包含:
					IL_26A:
					num2 = 37;
					text = string.Concat(new string[]
					{
						" Not (",
						text,
						" Like '%",
						text2,
						"%')"
					});
					break;
				case o\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3000\u3000.FilterModeEnum.不类似:
					IL_326:
					num2 = 45;
					text = string.Concat(new string[]
					{
						" Not (",
						text,
						" Like '",
						text2,
						"')"
					});
					break;
				case o\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3000\u3000.FilterModeEnum.开头不是:
					IL_2A1:
					num2 = 39;
					text = string.Concat(new string[]
					{
						" Not (",
						text,
						" Like '",
						text2,
						"%')"
					});
					break;
				case o\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3000\u3000.FilterModeEnum.结尾不是:
					IL_2D8:
					num2 = 41;
					text = string.Concat(new string[]
					{
						" Not (",
						text,
						" Like '%",
						text2,
						"')"
					});
					break;
				}
				IL_358:
				num2 = 47;
				Filter.OoO.ooo0Oo_00.(this.O.o_OO., text, true);
				IL_369:
				num2 = 48;
				base.DialogResult = DialogResult.OK;
				IL_373:
				goto IL_489;
				IL_378:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_44A:
				goto IL_47E;
				IL_44C:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_45C:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_44C;
			}
			IL_47E:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_489:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06003421 RID: 13345 RVA: 0x001579EC File Offset: 0x00155BEC
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.O.o_OO. = (o\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3000\u3000.FilterModeEnum)this.o_o__.O.().SelectedIndex;
		}

		// Token: 0x06003422 RID: 13346 RVA: 0x001579FF File Offset: 0x00155BFF
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x04001530 RID: 5424
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04001531 RID: 5425
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001532 RID: 5426
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x04001533 RID: 5427
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001534 RID: 5428
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001535 RID: 5429
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x04001536 RID: 5430
		private Table <<EMPTY_NAME>>;

		// Token: 0x04001537 RID: 5431
		private Col <<EMPTY_NAME>>;

		// Token: 0x04001538 RID: 5432
		private o\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3000\u3000.FilterModeEnum <<EMPTY_NAME>>;

		// Token: 0x02000356 RID: 854
		public enum FilterModeEnum
		{
			// Token: 0x0400153A RID: 5434
			等于,
			// Token: 0x0400153B RID: 5435
			包含,
			// Token: 0x0400153C RID: 5436
			类似,
			// Token: 0x0400153D RID: 5437
			开头是,
			// Token: 0x0400153E RID: 5438
			结尾是,
			// Token: 0x0400153F RID: 5439
			不等于,
			// Token: 0x04001540 RID: 5440
			不包含,
			// Token: 0x04001541 RID: 5441
			不类似,
			// Token: 0x04001542 RID: 5442
			开头不是,
			// Token: 0x04001543 RID: 5443
			结尾不是
		}
	}
}
