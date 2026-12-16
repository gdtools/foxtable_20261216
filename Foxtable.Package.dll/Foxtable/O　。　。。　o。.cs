using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Foxtable.Syscmd;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200034D RID: 845
	[DesignerGenerated]
	internal partial class O\u3000\u3002\u3000\u3002\u3002\u3000o\u3002 : Form
	{
		// Token: 0x06003382 RID: 13186 RVA: 0x00152228 File Offset: 0x00150428
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.O.Oo_0o0oo_. != null)
				{
					this.O.Oo_0o0oo_..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x06003383 RID: 13187 RVA: 0x00152268 File Offset: 0x00150468
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.o_.0O00O0___0O.(new C1Button());
			this.oOo_O0.oO0o__.(new C1Button());
			this.oOo_O0.oO0o__.(new Label());
			this.oOo_O0.oO0o__.(new C1DateEdit());
			this.oOo_O0.oO0o__.(new C1ComboBox());
			((ISupportInitialize)this.Oo.__.()).BeginInit();
			base.SuspendLayout();
			this.Oo.__.().DialogResult = DialogResult.Cancel;
			this.Oo.__.().Location = new Point(240, 121);
			this.Oo.__.().Margin = new Padding(4, 5, 4, 5);
			this.Oo.__.().Name = "Button2";
			this.Oo.__.().Size = new Size(112, 35);
			this.Oo.__.().TabIndex = 2;
			this.Oo.__.().Text = "取消";
			this.Oo.__.().UseVisualStyleBackColor = true;
			this.o_OO00__o.o_o_.().Location = new Point(102, 121);
			this.o_OO00__o.o_o_.().Margin = new Padding(4, 5, 4, 5);
			this.o_OO00__o.o_o_.().Name = "Button1";
			this.o_OO00__o.o_o_.().Size = new Size(112, 35);
			this.o_OO00__o.o_o_.().TabIndex = 1;
			this.o_OO00__o.o_o_.().Text = "确定";
			this.o_OO00__o.o_o_.().UseVisualStyleBackColor = true;
			this.oOo_O0.oO0o__.().AutoSize = true;
			this.oOo_O0.oO0o__.().Location = new Point(19, 18);
			this.oOo_O0.oO0o__.().Margin = new Padding(4, 0, 4, 0);
			this.oOo_O0.oO0o__.().Name = "Label1";
			this.oOo_O0.oO0o__.().Size = new Size(62, 18);
			this.oOo_O0.oO0o__.().TabIndex = 9;
			this.oOo_O0.oO0o__.().Text = "Label1";
			this.Oo.__.().AllowSpinLoop = false;
			this.Oo.__.().BorderStyle = BorderStyle.FixedSingle;
			this.Oo.__.().Calendar.Font = new Font("Tahoma", 8f);
			this.Oo.__.().Calendar.VisualStyle = VisualStyle.Office2007Silver;
			this.Oo.__.().Calendar.VisualStyleBaseStyle = VisualStyle.Office2007Silver;
			this.Oo.__.().DateTimeInput = false;
			this.Oo.__.().EmptyAsNull = true;
			this.Oo.__.().Font = new Font("宋体", 10f, FontStyle.Regular, GraphicsUnit.Point, 134);
			this.Oo.__.().FormatType = FormatTypeEnum.CustomFormat;
			this.Oo.__.().ImagePadding = new Padding(0);
			this.Oo.__.().Location = new Point(166, 59);
			this.Oo.__.().Margin = new Padding(4, 5, 4, 5);
			this.Oo.__.().MaskInfo.ShowLiterals = ShowLiteralsEnum.WhenPrevFilled;
			this.Oo.__.().Name = "C1DateEdit1";
			this.Oo.__.().Size = new Size(266, 28);
			this.Oo.__.().TabIndex = 0;
			this.Oo.__.().Tag = null;
			this.Oo.__.().VisibleButtons = DropDownControlButtonFlags.DropDown;
			this.Oo.__.().VisualStyle = VisualStyle.Office2007Silver;
			this.Oo.__.().VisualStyleBaseStyle = VisualStyle.Office2007Silver;
			this.oOo_O0.oO0o__.().Location = new Point(22, 60);
			this.oOo_O0.oO0o__.().Margin = new Padding(3, 4, 3, 4);
			this.oOo_O0.oO0o__.().Name = "ComboBox1";
			this.oOo_O0.oO0o__.().Size = new Size(136, 26);
			this.oOo_O0.oO0o__.().TabIndex = 10;
			base.AcceptButton = this.o_OO00__o.o_o_.();
			base.AutoScaleDimensions = new SizeF(9f, 18f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.CancelButton = this.Oo.__.();
			base.ClientSize = new Size(454, 175);
			base.Controls.Add(this.oOo_O0.oO0o__.());
			base.Controls.Add(this.Oo.__.());
			base.Controls.Add(this.Oo.__.());
			base.Controls.Add(this.o_OO00__o.o_o_.());
			base.Controls.Add(this.oOo_O0.oO0o__.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.Margin = new Padding(4, 5, 4, 5);
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "o.o.o.l.";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "日期筛选";
			((ISupportInitialize)this.Oo.__.()).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x06003384 RID: 13188 RVA: 0x001526D8 File Offset: 0x001508D8
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oOo_O0.oO0o__.;
		}

		// Token: 0x06003385 RID: 13189 RVA: 0x001526E0 File Offset: 0x001508E0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.oOo_O0.oO0o__. = A_0;
		}

		// Token: 0x06003386 RID: 13190 RVA: 0x001526E9 File Offset: 0x001508E9
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o_.0O00O0___0O.;
		}

		// Token: 0x06003387 RID: 13191 RVA: 0x001526F4 File Offset: 0x001508F4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o_OO00__o.o_o_.);
			C1Button c1Button = this.o_.0O00O0___0O.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o_.0O00O0___0O. = A_0;
			c1Button = this.o_.0O00O0___0O.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06003388 RID: 13192 RVA: 0x00152737 File Offset: 0x00150937
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O.Oo_0o0oo_.;
		}

		// Token: 0x06003389 RID: 13193 RVA: 0x0015273F File Offset: 0x0015093F
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O.Oo_0o0oo_. = A_0;
		}

		// Token: 0x0600338A RID: 13194 RVA: 0x00152748 File Offset: 0x00150948
		[CompilerGenerated]
		internal virtual C1DateEdit <<EMPTY_NAME>>()
		{
			return this.O.Oo_0o0oo_.;
		}

		// Token: 0x0600338B RID: 13195 RVA: 0x00152750 File Offset: 0x00150950
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1DateEdit A_0)
		{
			this.O.Oo_0o0oo_. = A_0;
		}

		// Token: 0x0600338C RID: 13196 RVA: 0x00152759 File Offset: 0x00150959
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.O.Oo_0o0oo_.;
		}

		// Token: 0x0600338D RID: 13197 RVA: 0x00152764 File Offset: 0x00150964
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			EventHandler value = new EventHandler(this.Oo.__.);
			C1ComboBox o.Oo_0o0oo_. = this.O.Oo_0o0oo_.;
			if (o.Oo_0o0oo_. != null)
			{
				o.Oo_0o0oo_..SelectedIndexChanged -= value;
			}
			this.O.Oo_0o0oo_. = A_0;
			o.Oo_0o0oo_. = this.O.Oo_0o0oo_.;
			if (o.Oo_0o0oo_. != null)
			{
				o.Oo_0o0oo_..SelectedIndexChanged += value;
			}
		}

		// Token: 0x0600338E RID: 13198 RVA: 0x001527A8 File Offset: 0x001509A8
		public O\u3000\u3002\u3000\u3002\u3002\u3000o\u3002(Table A_0, Col A_1, O\u3000\u3002\u3000\u3002\u3002\u3000o\u3002.FilterModeEnum A_2)
		{
			base.FormClosed += this.Oo.__.;
			this.oOo_O0.oO0o__.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
			this.O.Oo_0o0oo_. = A_0;
			this.O.Oo_0o0oo_. = A_1;
			this.O.Oo_0o0oo_. = A_2;
			this.oOo_O0.oO0o__.().Text = A_1.Name + ":";
			this.Oo.__.().EditMask = A_0.foxGrid.Cols[A_1.Name].EditMask;
			this.Oo.__.().CustomFormat = A_0.foxGrid.Cols[A_1.Name].Format;
			if (A_1.DataCol.DateTimeFormat != DateTimeFormatEnum.Date)
			{
				this.Oo.__.().VisibleButtons = DropDownControlButtonFlags.None;
			}
			this.oOo_O0.oO0o__.().Items.AddRange(Enum.GetNames(typeof(O\u3000\u3002\u3000\u3002\u3002\u3000o\u3002.FilterModeEnum)));
			this.oOo_O0.oO0o__.().MaxDropDownItems = this.oOo_O0.oO0o__.().Items.Count;
			this.oOo_O0.oO0o__.().SelectedIndex = (int)this.O.Oo_0o0oo_.;
		}

		// Token: 0x0600338F RID: 13199 RVA: 0x001528C8 File Offset: 0x00150AC8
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
				bool flag = OooOOoOOo.Oo._oOo0Oo__oo.(this.O.Oo_0o0oo_.);
				IL_15:
				num2 = 3;
				if (!flag)
				{
					goto IL_36;
				}
				IL_1A:
				num2 = 4;
				string text = OooOOoOOo.O0Oo.o_0.(this.O.Oo_0o0oo_..Name, this.O.Oo_0o0oo_.);
				goto IL_54;
				IL_36:
				num2 = 6;
				text = "[" + this.O.Oo_0o0oo_..Name + "]";
				IL_54:
				num2 = 7;
				if (this.Oo.__.().Value != DBNull.Value)
				{
					goto IL_AC;
				}
				IL_68:
				num2 = 8;
				O\u3000\u3002\u3000\u3002\u3002\u3000o\u3002.FilterModeEnum o.Oo_0o0oo_. = this.O.Oo_0o0oo_.;
				if (o.Oo_0o0oo_. != O\u3000\u3002\u3000\u3002\u3002\u3000o\u3002.FilterModeEnum.等于)
				{
					if (o.Oo_0o0oo_. != O\u3000\u3002\u3000\u3002\u3002\u3000o\u3002.FilterModeEnum.不等于)
					{
						goto IL_266;
					}
					IL_96:
					num2 = 12;
					text += " Is Not Null";
					goto IL_24B;
				}
				IL_80:
				num2 = 10;
				text += " Is Null";
				goto IL_24B;
				IL_AC:
				num2 = 17;
				string text2 = Strings.Format(Conversions.ToDate(this.Oo.__.().Value), "MM/dd/yyyy HH:mm:ss");
				IL_D0:
				num2 = 18;
				if (!flag)
				{
					goto IL_163;
				}
				IL_D9:
				num2 = 19;
				if (this.O.Oo_0o0oo_..DataTable.SourceType != 1)
				{
					goto IL_107;
				}
				IL_EF:
				num2 = 20;
				text2 = "#" + text2 + "#";
				goto IL_179;
				IL_107:
				num2 = 22;
				if (this.O.Oo_0o0oo_..DataTable.SourceType != 2)
				{
					goto IL_135;
				}
				IL_11D:
				num2 = 23;
				text2 = "'" + text2 + "'";
				goto IL_179;
				IL_135:
				num2 = 25;
				if (this.O.Oo_0o0oo_..DataTable.SourceType != 3)
				{
					goto IL_179;
				}
				IL_14B:
				num2 = 26;
				text2 = "TO_DATE('" + text2 + "', 'MM/DD/YYYY HH24:MI:SS')";
				goto IL_179;
				IL_163:
				num2 = 28;
				text2 = "#" + text2 + "#";
				IL_179:
				num2 = 29;
				switch (this.O.Oo_0o0oo_.)
				{
				case O\u3000\u3002\u3000\u3002\u3002\u3000o\u3002.FilterModeEnum.等于:
					IL_1A8:
					num2 = 31;
					text = text + " = " + text2;
					break;
				case O\u3000\u3002\u3000\u3002\u3002\u3000o\u3002.FilterModeEnum.早于:
					IL_223:
					num2 = 39;
					text = text + " < " + text2;
					break;
				case O\u3000\u3002\u3000\u3002\u3002\u3000o\u3002.FilterModeEnum.晚于:
					IL_1F9:
					num2 = 35;
					text = text + " > " + text2;
					break;
				case O\u3000\u3002\u3000\u3002\u3002\u3000o\u3002.FilterModeEnum.不等于:
					IL_1C0:
					num2 = 33;
					text = string.Concat(new string[]
					{
						text,
						" <> ",
						text2,
						" Or ",
						text,
						"Is Null"
					});
					break;
				case O\u3000\u3002\u3000\u3002\u3002\u3000o\u3002.FilterModeEnum.不早于:
					IL_238:
					num2 = 41;
					text = text + " >= " + text2;
					break;
				case O\u3000\u3002\u3000\u3002\u3002\u3000o\u3002.FilterModeEnum.不晚于:
					IL_20E:
					num2 = 37;
					text = text + " <= " + text2;
					break;
				}
				IL_24B:
				num2 = 43;
				Filter.OoO.ooo0Oo_00.(this.O.Oo_0o0oo_., text, true);
				IL_25C:
				num2 = 44;
				base.DialogResult = DialogResult.OK;
				IL_266:
				goto IL_36C;
				IL_26B:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_32D:
				goto IL_361;
				IL_32F:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_33F:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_32F;
			}
			IL_361:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_36C:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06003390 RID: 13200 RVA: 0x00152C68 File Offset: 0x00150E68
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.O.Oo_0o0oo_. = (O\u3000\u3002\u3000\u3002\u3002\u3000o\u3002.FilterModeEnum)this.oOo_O0.oO0o__.().SelectedIndex;
		}

		// Token: 0x06003391 RID: 13201 RVA: 0x00152C7B File Offset: 0x00150E7B
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x040014D7 RID: 5335
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x040014D8 RID: 5336
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040014D9 RID: 5337
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040014DA RID: 5338
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040014DB RID: 5339
		[CompilerGenerated]
		private C1DateEdit <<EMPTY_NAME>>;

		// Token: 0x040014DC RID: 5340
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x040014DD RID: 5341
		private Table <<EMPTY_NAME>>;

		// Token: 0x040014DE RID: 5342
		private Col <<EMPTY_NAME>>;

		// Token: 0x040014DF RID: 5343
		private O\u3000\u3002\u3000\u3002\u3002\u3000o\u3002.FilterModeEnum <<EMPTY_NAME>>;

		// Token: 0x0200034E RID: 846
		internal enum FilterModeEnum
		{
			// Token: 0x040014E1 RID: 5345
			等于,
			// Token: 0x040014E2 RID: 5346
			早于,
			// Token: 0x040014E3 RID: 5347
			晚于,
			// Token: 0x040014E4 RID: 5348
			不等于,
			// Token: 0x040014E5 RID: 5349
			不早于,
			// Token: 0x040014E6 RID: 5350
			不晚于
		}
	}
}
