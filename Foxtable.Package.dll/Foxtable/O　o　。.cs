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
	// Token: 0x02000351 RID: 849
	[DesignerGenerated]
	internal partial class O\u3000o\u3000\u3002 : Form
	{
		// Token: 0x060033E4 RID: 13284 RVA: 0x00155284 File Offset: 0x00153484
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.o_ooo.oOOO_. != null)
				{
					this.o_ooo.oOOO_..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x060033E5 RID: 13285 RVA: 0x001552C4 File Offset: 0x001534C4
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.o00oOooO.o.(new C1Button());
			this.oO.O_0OOO__.(new C1Button());
			this.o_ooo.oOOO_.(new Label());
			this.oO.O_0OOO__.(new C1NumericEdit());
			this.o_ooo.oOOO_.(new C1ComboBox());
			((ISupportInitialize)this.oO.O_0OOO__.()).BeginInit();
			base.SuspendLayout();
			this.oO.O_0OOO__.().DialogResult = DialogResult.Cancel;
			this.oO.O_0OOO__.().Location = new Point(210, 121);
			this.oO.O_0OOO__.().Margin = new Padding(4, 5, 4, 5);
			this.oO.O_0OOO__.().Name = "Button2";
			this.oO.O_0OOO__.().Size = new Size(112, 35);
			this.oO.O_0OOO__.().TabIndex = 2;
			this.oO.O_0OOO__.().Text = "取消";
			this.oO.O_0OOO__.().UseVisualStyleBackColor = true;
			this.o00oOooO.o.().Location = new Point(73, 121);
			this.o00oOooO.o.().Margin = new Padding(4, 5, 4, 5);
			this.o00oOooO.o.().Name = "Button1";
			this.o00oOooO.o.().Size = new Size(112, 35);
			this.o00oOooO.o.().TabIndex = 1;
			this.o00oOooO.o.().Text = "确定";
			this.o00oOooO.o.().UseVisualStyleBackColor = true;
			this.oO.O_0OOO__.().AutoSize = true;
			this.oO.O_0OOO__.().Location = new Point(19, 18);
			this.oO.O_0OOO__.().Margin = new Padding(4, 0, 4, 0);
			this.oO.O_0OOO__.().Name = "Label1";
			this.oO.O_0OOO__.().Size = new Size(62, 18);
			this.oO.O_0OOO__.().TabIndex = 4;
			this.oO.O_0OOO__.().Text = "Label1";
			this.oO.O_0OOO__.().BorderStyle = BorderStyle.FixedSingle;
			this.oO.O_0OOO__.().Calculator.BackColor = Color.FromArgb(240, 241, 242);
			this.oO.O_0OOO__.().Calculator.VisualStyle = VisualStyle.Office2007Silver;
			this.oO.O_0OOO__.().Calculator.VisualStyleBaseStyle = VisualStyle.Office2007Silver;
			this.oO.O_0OOO__.().Font = new Font("宋体", 10f, FontStyle.Regular, GraphicsUnit.Point, 134);
			this.oO.O_0OOO__.().ImagePadding = new Padding(0);
			this.oO.O_0OOO__.().Location = new Point(165, 60);
			this.oO.O_0OOO__.().Margin = new Padding(4, 5, 4, 5);
			this.oO.O_0OOO__.().Name = "C1NumericEdit1";
			this.oO.O_0OOO__.().Size = new Size(212, 28);
			this.oO.O_0OOO__.().TabIndex = 0;
			this.oO.O_0OOO__.().Tag = null;
			this.oO.O_0OOO__.().VisibleButtons = DropDownControlButtonFlags.DropDown;
			this.oO.O_0OOO__.().VisualStyle = VisualStyle.Office2007Silver;
			this.oO.O_0OOO__.().VisualStyleBaseStyle = VisualStyle.Office2007Silver;
			this.oO.O_0OOO__.().DropDownStyle = DropDownStyle.DropDownList;
			this.oO.O_0OOO__.().Location = new Point(22, 61);
			this.oO.O_0OOO__.().Margin = new Padding(3, 4, 3, 4);
			this.oO.O_0OOO__.().Name = "ComboBox1";
			this.oO.O_0OOO__.().Size = new Size(134, 26);
			this.oO.O_0OOO__.().TabIndex = 5;
			base.AcceptButton = this.o00oOooO.o.();
			base.AutoScaleDimensions = new SizeF(9f, 18f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.CancelButton = this.oO.O_0OOO__.();
			base.ClientSize = new Size(397, 175);
			base.Controls.Add(this.oO.O_0OOO__.());
			base.Controls.Add(this.oO.O_0OOO__.());
			base.Controls.Add(this.oO.O_0OOO__.());
			base.Controls.Add(this.o00oOooO.o.());
			base.Controls.Add(this.oO.O_0OOO__.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.Margin = new Padding(4, 5, 4, 5);
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "o.1.o1O_.";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "数值筛选";
			((ISupportInitialize)this.oO.O_0OOO__.()).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x060033E6 RID: 13286 RVA: 0x00155702 File Offset: 0x00153902
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o_ooo.oOOO_.;
		}

		// Token: 0x060033E7 RID: 13287 RVA: 0x0015570A File Offset: 0x0015390A
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.o_ooo.oOOO_. = A_0;
		}

		// Token: 0x060033E8 RID: 13288 RVA: 0x00155713 File Offset: 0x00153913
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oOO_OoO_OO_o._.;
		}

		// Token: 0x060033E9 RID: 13289 RVA: 0x0015571C File Offset: 0x0015391C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oO.oO00.);
			C1Button c1Button = this.oOO_OoO_OO_o._.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.oOO_OoO_OO_o._. = A_0;
			c1Button = this.oOO_OoO_OO_o._.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x060033EA RID: 13290 RVA: 0x0015575F File Offset: 0x0015395F
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.o_ooo.oOOO_.;
		}

		// Token: 0x060033EB RID: 13291 RVA: 0x00155767 File Offset: 0x00153967
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.o_ooo.oOOO_. = A_0;
		}

		// Token: 0x060033EC RID: 13292 RVA: 0x00155770 File Offset: 0x00153970
		[CompilerGenerated]
		internal virtual C1NumericEdit <<EMPTY_NAME>>()
		{
			return this.o_ooo.oOOO_.;
		}

		// Token: 0x060033ED RID: 13293 RVA: 0x00155778 File Offset: 0x00153978
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1NumericEdit A_0)
		{
			this.o_ooo.oOOO_. = A_0;
		}

		// Token: 0x060033EE RID: 13294 RVA: 0x00155781 File Offset: 0x00153981
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.o_ooo.oOOO_.;
		}

		// Token: 0x060033EF RID: 13295 RVA: 0x0015578C File Offset: 0x0015398C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			EventHandler value = new EventHandler(this.oo0o_0_0._0.);
			C1ComboBox c1ComboBox = this.o_ooo.oOOO_.;
			if (c1ComboBox != null)
			{
				c1ComboBox.SelectedIndexChanged -= value;
			}
			this.o_ooo.oOOO_. = A_0;
			c1ComboBox = this.o_ooo.oOOO_.;
			if (c1ComboBox != null)
			{
				c1ComboBox.SelectedIndexChanged += value;
			}
		}

		// Token: 0x060033F0 RID: 13296 RVA: 0x001557D0 File Offset: 0x001539D0
		public O\u3000o\u3000\u3002(Table A_0, Col A_1, O\u3000o\u3000\u3002.FilterModeEnum A_2)
		{
			base.FormClosed += this.oO.O_0OOO__.;
			this.oO.O_0OOO__.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
			this.O0oo0O._Oo0o_. = A_0;
			this.o_ooo.oOOO_. = A_1;
			this.o_ooo.oOOO_. = A_2;
			this.oO.O_0OOO__.().Text = A_1.Name + ":";
			this.oO.O_0OOO__.().DataType = A_0.foxGrid.Cols[A_1.Name].DataType;
			this.oO.O_0OOO__.().Items.AddRange(Enum.GetNames(typeof(O\u3000o\u3000\u3002.FilterModeEnum)));
			this.oO.O_0OOO__.().MaxDropDownItems = this.oO.O_0OOO__.().Items.Count;
			this.oO.O_0OOO__.().SelectedIndex = (int)this.o_ooo.oOOO_.;
		}

		// Token: 0x060033F1 RID: 13297 RVA: 0x001558B4 File Offset: 0x00153AB4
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
				bool flag = OooOOoOOo.Oo._oOo0Oo__oo.(this.O0oo0O._Oo0o_.);
				IL_15:
				num2 = 3;
				if (!flag)
				{
					goto IL_36;
				}
				IL_1A:
				num2 = 4;
				string text = OooOOoOOo.O0Oo.o_0.(this.o_ooo.oOOO_..Name, this.O0oo0O._Oo0o_.);
				goto IL_54;
				IL_36:
				num2 = 6;
				text = "[" + this.o_ooo.oOOO_..Name + "]";
				IL_54:
				num2 = 7;
				if (this.oO.O_0OOO__.().Value != DBNull.Value)
				{
					goto IL_AC;
				}
				IL_68:
				num2 = 8;
				O\u3000o\u3000\u3002.FilterModeEnum filterModeEnum = this.o_ooo.oOOO_.;
				if (filterModeEnum != O\u3000o\u3000\u3002.FilterModeEnum.等于)
				{
					if (filterModeEnum != O\u3000o\u3000\u3002.FilterModeEnum.不等于)
					{
						goto IL_1F0;
					}
					IL_96:
					num2 = 12;
					text += " Is Not Null";
					goto IL_1D5;
				}
				IL_80:
				num2 = 10;
				text += " Is Null";
				goto IL_1D5;
				IL_AC:
				num2 = 17;
				switch (this.o_ooo.oOOO_.)
				{
				case O\u3000o\u3000\u3002.FilterModeEnum.等于:
					IL_DB:
					num2 = 19;
					text = text + " = " + this.oO.O_0OOO__.().Value.ToString();
					break;
				case O\u3000o\u3000\u3002.FilterModeEnum.大于:
					IL_14B:
					num2 = 23;
					text = text + " > " + this.oO.O_0OOO__.().Value.ToString();
					break;
				case O\u3000o\u3000\u3002.FilterModeEnum.小于:
					IL_191:
					num2 = 27;
					text = text + " < " + this.oO.O_0OOO__.().Value.ToString();
					break;
				case O\u3000o\u3000\u3002.FilterModeEnum.不等于:
					IL_101:
					num2 = 21;
					text = string.Concat(new string[]
					{
						text,
						" <> ",
						this.oO.O_0OOO__.().Value.ToString(),
						" Or ",
						text,
						" Is Null"
					});
					break;
				case O\u3000o\u3000\u3002.FilterModeEnum.不大于:
					IL_16E:
					num2 = 25;
					text = text + " <= " + this.oO.O_0OOO__.().Value.ToString();
					break;
				case O\u3000o\u3000\u3002.FilterModeEnum.不小于:
					IL_1B4:
					num2 = 29;
					text = text + " >= " + this.oO.O_0OOO__.().Value.ToString();
					break;
				}
				IL_1D5:
				num2 = 31;
				Filter.OoO.ooo0Oo_00.(this.O0oo0O._Oo0o_., text, true);
				IL_1E6:
				num2 = 32;
				base.DialogResult = DialogResult.OK;
				IL_1F0:
				goto IL_2C6;
				IL_1F5:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_287:
				goto IL_2BB;
				IL_289:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_299:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_289;
			}
			IL_2BB:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_2C6:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x060033F2 RID: 13298 RVA: 0x00155BAC File Offset: 0x00153DAC
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.o_ooo.oOOO_. = (O\u3000o\u3000\u3002.FilterModeEnum)this.oO.O_0OOO__.().SelectedIndex;
		}

		// Token: 0x060033F3 RID: 13299 RVA: 0x00155BBF File Offset: 0x00153DBF
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x0400150F RID: 5391
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04001510 RID: 5392
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001511 RID: 5393
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001512 RID: 5394
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001513 RID: 5395
		[CompilerGenerated]
		private C1NumericEdit <<EMPTY_NAME>>;

		// Token: 0x04001514 RID: 5396
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x04001515 RID: 5397
		private Table <<EMPTY_NAME>>;

		// Token: 0x04001516 RID: 5398
		private Col <<EMPTY_NAME>>;

		// Token: 0x04001517 RID: 5399
		private O\u3000o\u3000\u3002.FilterModeEnum <<EMPTY_NAME>>;

		// Token: 0x02000352 RID: 850
		internal enum FilterModeEnum
		{
			// Token: 0x04001519 RID: 5401
			等于,
			// Token: 0x0400151A RID: 5402
			大于,
			// Token: 0x0400151B RID: 5403
			小于,
			// Token: 0x0400151C RID: 5404
			不等于,
			// Token: 0x0400151D RID: 5405
			不大于,
			// Token: 0x0400151E RID: 5406
			不小于
		}
	}
}
