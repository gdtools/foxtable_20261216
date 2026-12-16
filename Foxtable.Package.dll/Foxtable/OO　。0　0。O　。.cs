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
	// Token: 0x020002A4 RID: 676
	[DesignerGenerated]
	internal partial class OO\u3000\u30020\u30000\u3002O\u3000\u3002\u3000 : System.Windows.Forms.Form
	{
		// Token: 0x060023B5 RID: 9141 RVA: 0x000F6FD4 File Offset: 0x000F51D4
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

		// Token: 0x060023B6 RID: 9142 RVA: 0x000F7014 File Offset: 0x000F5214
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

		// Token: 0x060023B7 RID: 9143 RVA: 0x000F7371 File Offset: 0x000F5571
		[CompilerGenerated]
		internal virtual C1Chart <<EMPTY_NAME>>()
		{
			return this.O.__O_OoO.;
		}

		// Token: 0x060023B8 RID: 9144 RVA: 0x000F737C File Offset: 0x000F557C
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

		// Token: 0x060023B9 RID: 9145 RVA: 0x000F73BF File Offset: 0x000F55BF
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O.__O_OoO.;
		}

		// Token: 0x060023BA RID: 9146 RVA: 0x000F73C8 File Offset: 0x000F55C8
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

		// Token: 0x060023BB RID: 9147 RVA: 0x000F740B File Offset: 0x000F560B
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O0.OOo.;
		}

		// Token: 0x060023BC RID: 9148 RVA: 0x000F7414 File Offset: 0x000F5614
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

		// Token: 0x060023BD RID: 9149 RVA: 0x000F7457 File Offset: 0x000F5657
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O_OO0O_Oooo.O.;
		}

		// Token: 0x060023BE RID: 9150 RVA: 0x000F7460 File Offset: 0x000F5660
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

		// Token: 0x060023BF RID: 9151 RVA: 0x000F74A3 File Offset: 0x000F56A3
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O00o0000_.0_o.;
		}

		// Token: 0x060023C0 RID: 9152 RVA: 0x000F74AC File Offset: 0x000F56AC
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

		// Token: 0x060023C1 RID: 9153 RVA: 0x000F74EF File Offset: 0x000F56EF
		public OO\u3000\u30020\u30000\u3002O\u3000\u3002\u3000()
		{
			base.FormClosed += this.o.OO_0o.;
			this.o.OO_0o.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
		}

		// Token: 0x060023C2 RID: 9154 RVA: 0x000F7524 File Offset: 0x000F5724
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			new Chart(this.o.OO_0o.()).Print(false, true);
		}

		// Token: 0x060023C3 RID: 9155 RVA: 0x000F7538 File Offset: 0x000F5738
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			new Chart(this.o.OO_0o.()).CopyImage();
		}

		// Token: 0x060023C4 RID: 9156 RVA: 0x000F754C File Offset: 0x000F574C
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

		// Token: 0x060023C5 RID: 9157 RVA: 0x000F7658 File Offset: 0x000F5858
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

		// Token: 0x060023C6 RID: 9158 RVA: 0x000F76EC File Offset: 0x000F58EC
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

		// Token: 0x060023C7 RID: 9159 RVA: 0x000F777A File Offset: 0x000F597A
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x04000ECA RID: 3786
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04000ECB RID: 3787
		[CompilerGenerated]
		private C1Chart <<EMPTY_NAME>>;

		// Token: 0x04000ECC RID: 3788
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04000ECD RID: 3789
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04000ECE RID: 3790
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04000ECF RID: 3791
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;
	}
}
