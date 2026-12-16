using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Chart;
using C1.Win.C1Input;
using Foxtable.WinForm;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020002B4 RID: 692
	[DesignerGenerated]
	internal partial class OO\u3000\u30020\u30000\u3002O\u3000\u3002\u3000 : System.Windows.Forms.Form
	{
		// Token: 0x060025D9 RID: 9689 RVA: 0x00116B64 File Offset: 0x00114D64
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.oO0O0_oo.0o. != null)
				{
					this.oO0O0_oo.0o..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x060025DA RID: 9690 RVA: 0x00116BA4 File Offset: 0x00114DA4
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(OO\u3000\u30020\u30000\u3002O\u3000\u3002\u3000));
			this.O.__O_OoO.(new C1Chart());
			this.O00o0000_.0_o.(new C1Button());
			this.O0.OOo.(new C1Button());
			this.O_OO0O_Oooo.O.(new C1Button());
			this.O.__O_OoO.(new C1Button());
			((ISupportInitialize)this.o.OO_0o.()).BeginInit();
			base.SuspendLayout();
			this.o.OO_0o.().Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
			this.o.OO_0o.().Location = new Point(12, 12);
			this.o.OO_0o.().Name = "C1Chart1";
			this.o.OO_0o.().PropBag = componentResourceManager.GetString("C1Chart1.PropBag");
			this.o.OO_0o.().Size = new Size(814, 428);
			this.o.OO_0o.().TabIndex = 0;
			this.o_.0o.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.o_.0o.().Location = new Point(589, 459);
			this.o_.0o.().Name = "btnPrint";
			this.o_.0o.().Size = new Size(75, 23);
			this.o_.0o.().TabIndex = 1;
			this.o_.0o.().Text = "打印";
			this.o_.0o.().UseVisualStyleBackColor = true;
			this.o.0OOO_.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.o.0OOO_.().Location = new Point(670, 459);
			this.o.0OOO_.().Name = "btnCopy";
			this.o.0OOO_.().Size = new Size(75, 23);
			this.o.0OOO_.().TabIndex = 2;
			this.o.0OOO_.().Text = "复制";
			this.o.0OOO_.().UseVisualStyleBackColor = true;
			this.o.OO_0o.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.o.OO_0o.().Location = new Point(751, 459);
			this.o.OO_0o.().Name = "btnSave";
			this.o.OO_0o.().Size = new Size(75, 23);
			this.o.OO_0o.().TabIndex = 3;
			this.o.OO_0o.().Text = "保存";
			this.o.OO_0o.().UseVisualStyleBackColor = true;
			this.oO__O_O.oO00o.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Left);
			this.oO__O_O.oO00o.().Location = new Point(13, 459);
			this.oO__O_O.oO00o.().Name = "Button1";
			this.oO__O_O.oO00o.().Size = new Size(97, 23);
			this.oO__O_O.oO00o.().TabIndex = 4;
			this.oO__O_O.oO00o.().Text = "改变配色方案";
			this.oO__O_O.oO00o.().UseVisualStyleBackColor = true;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(838, 494);
			base.Controls.Add(this.oO__O_O.oO00o.());
			base.Controls.Add(this.o.OO_0o.());
			base.Controls.Add(this.o.0OOO_.());
			base.Controls.Add(this.o_.0o.());
			base.Controls.Add(this.o.OO_0o.());
			base.MinimizeBox = false;
			base.Name = "O..O0oO.";
			base.ShowIcon = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "图表";
			((ISupportInitialize)this.o.OO_0o.()).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x060025DB RID: 9691 RVA: 0x00116F01 File Offset: 0x00115101
		[CompilerGenerated]
		internal virtual C1Chart <<EMPTY_NAME>>()
		{
			return this.O.__O_OoO.;
		}

		// Token: 0x060025DC RID: 9692 RVA: 0x00116F0C File Offset: 0x0011510C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Chart A_0)
		{
			MouseEventHandler value = new MouseEventHandler(this.o.OO_0o.);
			C1Chart o.__O_OoO. = this.O.__O_OoO.;
			if (o.__O_OoO. != null)
			{
				o.__O_OoO..MouseUp -= value;
			}
			this.O.__O_OoO. = A_0;
			o.__O_OoO. = this.O.__O_OoO.;
			if (o.__O_OoO. != null)
			{
				o.__O_OoO..MouseUp += value;
			}
		}

		// Token: 0x060025DD RID: 9693 RVA: 0x00116F4F File Offset: 0x0011514F
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O.__O_OoO.;
		}

		// Token: 0x060025DE RID: 9694 RVA: 0x00116F58 File Offset: 0x00115158
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oO__.o.);
			C1Button o.__O_OoO. = this.O.__O_OoO.;
			if (o.__O_OoO. != null)
			{
				o.__O_OoO..Click -= value;
			}
			this.O.__O_OoO. = A_0;
			o.__O_OoO. = this.O.__O_OoO.;
			if (o.__O_OoO. != null)
			{
				o.__O_OoO..Click += value;
			}
		}

		// Token: 0x060025DF RID: 9695 RVA: 0x00116F9B File Offset: 0x0011519B
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O0.OOo.;
		}

		// Token: 0x060025E0 RID: 9696 RVA: 0x00116FA4 File Offset: 0x001151A4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.OoO_O_.0_oo.);
			C1Button o0.OOo. = this.O0.OOo.;
			if (o0.OOo. != null)
			{
				o0.OOo..Click -= value;
			}
			this.O0.OOo. = A_0;
			o0.OOo. = this.O0.OOo.;
			if (o0.OOo. != null)
			{
				o0.OOo..Click += value;
			}
		}

		// Token: 0x060025E1 RID: 9697 RVA: 0x00116FE7 File Offset: 0x001151E7
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O_OO0O_Oooo.O.;
		}

		// Token: 0x060025E2 RID: 9698 RVA: 0x00116FF0 File Offset: 0x001151F0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o__0.0O_00.);
			C1Button o_OO0O_Oooo.O. = this.O_OO0O_Oooo.O.;
			if (o_OO0O_Oooo.O. != null)
			{
				o_OO0O_Oooo.O..Click -= value;
			}
			this.O_OO0O_Oooo.O. = A_0;
			o_OO0O_Oooo.O. = this.O_OO0O_Oooo.O.;
			if (o_OO0O_Oooo.O. != null)
			{
				o_OO0O_Oooo.O..Click += value;
			}
		}

		// Token: 0x060025E3 RID: 9699 RVA: 0x00117033 File Offset: 0x00115233
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O00o0000_.0_o.;
		}

		// Token: 0x060025E4 RID: 9700 RVA: 0x0011703C File Offset: 0x0011523C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o.OO_0o.);
			C1Button o00o0000_.0_o. = this.O00o0000_.0_o.;
			if (o00o0000_.0_o. != null)
			{
				o00o0000_.0_o..Click -= value;
			}
			this.O00o0000_.0_o. = A_0;
			o00o0000_.0_o. = this.O00o0000_.0_o.;
			if (o00o0000_.0_o. != null)
			{
				o00o0000_.0_o..Click += value;
			}
		}

		// Token: 0x060025E5 RID: 9701 RVA: 0x0011707F File Offset: 0x0011527F
		public OO\u3000\u30020\u30000\u3002O\u3000\u3002\u3000()
		{
			base.FormClosed += this.o.OO_0o.;
			this.o.OO_0o.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
		}

		// Token: 0x060025E6 RID: 9702 RVA: 0x001170B4 File Offset: 0x001152B4
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			new Chart(this.o.OO_0o.()).Print(false, true);
		}

		// Token: 0x060025E7 RID: 9703 RVA: 0x001170C8 File Offset: 0x001152C8
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			new Chart(this.o.OO_0o.()).CopyImage();
		}

		// Token: 0x060025E8 RID: 9704 RVA: 0x001170DC File Offset: 0x001152DC
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			Chart chart = new Chart(this.o.OO_0o.());
			SaveFileDialog saveFileDialog = new SaveFileDialog();
			saveFileDialog.Filter = "WMF|*.wmf|BMP|*.bmp|GIF|*.gif|JPEG|*.jpg|PNG|*.png|TIFF|*.tif|EMF|*.emf";
			saveFileDialog.FilterIndex = 0;
			if (saveFileDialog.ShowDialog() == DialogResult.OK)
			{
				string fileName = saveFileDialog.FileName;
				ImageFormat imageFormat = ImageFormat.Bmp;
				string left = Path.GetExtension(fileName).TrimStart(new char[]
				{
					'.'
				});
				if (Operators.CompareString(left, "wmf", true) == 0)
				{
					imageFormat = ImageFormat.Wmf;
				}
				else if (Operators.CompareString(left, "bmp", true) == 0)
				{
					imageFormat = ImageFormat.Bmp;
				}
				else if (Operators.CompareString(left, "gif", true) == 0)
				{
					imageFormat = ImageFormat.Gif;
				}
				else if (Operators.CompareString(left, "jpg", true) == 0)
				{
					imageFormat = ImageFormat.Jpeg;
				}
				else if (Operators.CompareString(left, "png", true) == 0)
				{
					imageFormat = ImageFormat.Png;
				}
				else if (Operators.CompareString(left, "tif", true) == 0)
				{
					imageFormat = ImageFormat.Tiff;
				}
				else if (Operators.CompareString(left, "emf", true) == 0)
				{
					imageFormat = ImageFormat.Emf;
				}
				chart.SaveImage(fileName, imageFormat);
			}
		}

		// Token: 0x060025E9 RID: 9705 RVA: 0x001171E8 File Offset: 0x001153E8
		private void <<EMPTY_NAME>>(object A_0, MouseEventArgs A_1)
		{
			Chart chart = new Chart(this.o.OO_0o.());
			int index;
			int num;
			ChartSeries chartSeries;
			ChartTypeEnum chartTypeEnum;
			if (chart.CoordToDataIndex(A_1.X, A_1.Y, ref index, ref num))
			{
				chartSeries = chart.SeriesList[index];
				chartTypeEnum = chart.ChartType;
			}
			else
			{
				if (!chart.CoordToDataIndex(A_1.X, A_1.Y, ref index, ref num))
				{
					return;
				}
				chartSeries = chart.SeriesList2[index];
				chartTypeEnum = chart.ChartType;
			}
			if (chartTypeEnum == ChartTypeEnum.Pie)
			{
				if (chartSeries.Offset == 20)
				{
					chartSeries.Offset = 0;
					return;
				}
				chartSeries.Offset = 20;
			}
		}

		// Token: 0x060025EA RID: 9706 RVA: 0x0011727C File Offset: 0x0011547C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			string[] names = Enum.GetNames(typeof(ColorGeneration));
			string text = Enum.GetName(typeof(ColorGeneration), this.o.OO_0o.().ColorGeneration);
			int num = names.Length - 1;
			for (int i = 0; i <= num; i++)
			{
				if (Operators.CompareString(names[i], text, true) == 0)
				{
					i++;
					if (i >= names.Length - 1)
					{
						i = 0;
					}
					text = names[i];
					this.o.OO_0o.().ColorGeneration = (ColorGeneration)Conversions.ToInteger(Enum.Parse(typeof(ColorGeneration), text));
					return;
				}
			}
		}

		// Token: 0x060025EB RID: 9707 RVA: 0x0011730A File Offset: 0x0011550A
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x04000FAF RID: 4015
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04000FB0 RID: 4016
		[CompilerGenerated]
		private C1Chart <<EMPTY_NAME>>;

		// Token: 0x04000FB1 RID: 4017
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04000FB2 RID: 4018
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04000FB3 RID: 4019
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04000FB4 RID: 4020
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;
	}
}
