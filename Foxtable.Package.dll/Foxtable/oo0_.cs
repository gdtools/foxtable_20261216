using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.C1Pdf;
using C1.Win.C1Document;
using C1.Win.C1Ribbon;
using C1.Win.FlexViewer;
using C1.Win.Map;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.Web.WebView2.WinForms;

namespace Foxtable
{
	// Token: 0x020000C5 RID: 197
	[DesignerGenerated]
	public partial class oo0_ : Form
	{
		// Token: 0x0600087B RID: 2171 RVA: 0x0003A130 File Offset: 0x00038330
		public oo0_()
		{
			this.o._O0oo0_O.();
		}

		// Token: 0x0600087C RID: 2172 RVA: 0x0003A140 File Offset: 0x00038340
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.O.0__OO_oOoOoo. != null)
				{
					this.O.0__OO_oOoOoo..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x0600087D RID: 2173 RVA: 0x0003A180 File Offset: 0x00038380
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.O.0__OO_oOoOoo. = new Container();
			this.o._O0oo0_O.(new C1PdfDocument());
			this.o._O0oo0_O.(new C1PdfDocumentSource(this.O.0__OO_oOoOoo.));
			this.o._O0oo0_O.(new C1FlexViewerDialog(this.O.0__OO_oOoOoo.));
			this.o._O0oo0_O.(new C1Map());
			this.o._O0oo0_O.(new WebView2());
			((ISupportInitialize)this.O000.o.()).BeginInit();
			((ISupportInitialize)this.O000.o.()).BeginInit();
			((ISupportInitialize)this.O000.o.()).BeginInit();
			base.SuspendLayout();
			this.O000.o.().DocumentInfo.Author = "";
			this.O000.o.().DocumentInfo.CreationDate = new DateTime(0L);
			this.O000.o.().DocumentInfo.Creator = "";
			this.O000.o.().DocumentInfo.Keywords = "";
			this.O000.o.().DocumentInfo.Producer = "ComponentOne C1Pdf";
			this.O000.o.().DocumentInfo.Subject = "";
			this.O000.o.().DocumentInfo.Title = "";
			this.O000.o.().MaxHeaderBookmarkLevel = 0;
			this.O000.o.().PdfVersion = "1.3";
			this.O000.o.().RefDC = null;
			this.O000.o.().RotateAngle = 0f;
			this.O000.o.().UseFastTextOut = true;
			this.O000.o.().UseFontShaping = true;
			this.O000.o.().AutoScaleDimensions = new SizeF(96f, 96f);
			this.O000.o.().AutoScaleMode = AutoScaleMode.Dpi;
			this.O000.o.().ClientSize = new Size(935, 603);
			this.O000.o.().Name = "C1FlexViewerDialog";
			this.O000.o.().Text = "C1FlexViewerDialog1";
			this.O000.o.().VisualStyleHolder = VisualStyle.Custom;
			this.O000.o.().DistanceScale.Alignment = ContentAlignment.BottomLeft;
			this.O000.o.().DistanceScale.BarStyle.BackColor = Color.Black;
			this.O000.o.().Enabled = false;
			this.O000.o.().Location = new Point(33, 12);
			this.O000.o.().Name = "C1Map1";
			this.O000.o.().PanTool.MarkerStyle.BackColor = Color.FromArgb(131, 176, 202);
			this.O000.o.().PanTool.MarkerStyle.BackColor2 = Color.FromArgb(185, 224, 245);
			this.O000.o.().PanTool.MarkerStyle.GradientStyle = GradientStyle.Vertical;
			this.O000.o.().PanTool.PanStyle.BackColor = Color.FromArgb(243, 243, 243);
			this.O000.o.().PanTool.PanStyle.BackColor2 = Color.FromArgb(204, 204, 204);
			this.O000.o.().PanTool.PanStyle.GradientStyle = GradientStyle.Vertical;
			this.O000.o.().PanTool.PanStyle.Stroke.Color = Color.FromArgb(168, 168, 168);
			this.O000.o.().PanTool.PanStyle.Stroke.Width = 1f;
			this.O000.o.().Proxy = null;
			this.O000.o.().Size = new Size(464, 294);
			this.O000.o.().TabIndex = 0;
			this.O000.o.().Text = "C1Map1";
			this.O000.o.().Viewport.Padding = new Padding(3);
			this.O000.o.().ZoomTool.ButtonStyle.BackColor = Color.FromArgb(243, 243, 243);
			this.O000.o.().ZoomTool.ButtonStyle.BackColor2 = Color.FromArgb(204, 204, 204);
			this.O000.o.().ZoomTool.ButtonStyle.Border.Bottom.Color = Color.FromArgb(168, 168, 168);
			this.O000.o.().ZoomTool.ButtonStyle.Border.Bottom.Width = 1f;
			this.O000.o.().ZoomTool.ButtonStyle.Border.Left.Color = Color.FromArgb(168, 168, 168);
			this.O000.o.().ZoomTool.ButtonStyle.Border.Left.Width = 1f;
			this.O000.o.().ZoomTool.ButtonStyle.Border.Right.Color = Color.FromArgb(168, 168, 168);
			this.O000.o.().ZoomTool.ButtonStyle.Border.Right.Width = 1f;
			this.O000.o.().ZoomTool.ButtonStyle.Border.RoundRadius.BottomLeft = 3;
			this.O000.o.().ZoomTool.ButtonStyle.Border.RoundRadius.BottomRight = 3;
			this.O000.o.().ZoomTool.ButtonStyle.Border.RoundRadius.TopLeft = 3;
			this.O000.o.().ZoomTool.ButtonStyle.Border.RoundRadius.TopRight = 3;
			this.O000.o.().ZoomTool.ButtonStyle.Border.Top.Color = Color.FromArgb(168, 168, 168);
			this.O000.o.().ZoomTool.ButtonStyle.Border.Top.Width = 1f;
			this.O000.o.().ZoomTool.ButtonStyle.GradientStyle = GradientStyle.Vertical;
			this.O000.o.().ZoomTool.Margin = new Padding(20, 70, 0, 0);
			this.O000.o.().ZoomTool.ThumbStyle.BackColor = Color.FromArgb(243, 243, 243);
			this.O000.o.().ZoomTool.ThumbStyle.BackColor2 = Color.FromArgb(131, 176, 202);
			this.O000.o.().ZoomTool.ThumbStyle.Border.Bottom.Color = Color.FromArgb(138, 176, 198);
			this.O000.o.().ZoomTool.ThumbStyle.Border.Bottom.Width = 1f;
			this.O000.o.().ZoomTool.ThumbStyle.Border.Left.Color = Color.FromArgb(138, 176, 198);
			this.O000.o.().ZoomTool.ThumbStyle.Border.Left.Width = 1f;
			this.O000.o.().ZoomTool.ThumbStyle.Border.Right.Color = Color.FromArgb(138, 176, 198);
			this.O000.o.().ZoomTool.ThumbStyle.Border.Right.Width = 1f;
			this.O000.o.().ZoomTool.ThumbStyle.Border.RoundRadius.BottomLeft = 3;
			this.O000.o.().ZoomTool.ThumbStyle.Border.RoundRadius.BottomRight = 3;
			this.O000.o.().ZoomTool.ThumbStyle.Border.RoundRadius.TopLeft = 3;
			this.O000.o.().ZoomTool.ThumbStyle.Border.RoundRadius.TopRight = 3;
			this.O000.o.().ZoomTool.ThumbStyle.Border.Top.Color = Color.FromArgb(138, 176, 198);
			this.O000.o.().ZoomTool.ThumbStyle.Border.Top.Width = 1f;
			this.O000.o.().ZoomTool.ThumbStyle.GradientStyle = GradientStyle.Vertical;
			this.O000.o.().ZoomTool.TrackStyle.BackColor = Color.FromArgb(203, 203, 203);
			this.O000.o.().ZoomTool.TrackStyle.Border.Bottom.Color = Color.FromArgb(168, 168, 168);
			this.O000.o.().ZoomTool.TrackStyle.Border.Bottom.Width = 1f;
			this.O000.o.().ZoomTool.TrackStyle.Border.Left.Color = Color.FromArgb(168, 168, 168);
			this.O000.o.().ZoomTool.TrackStyle.Border.Left.Width = 1f;
			this.O000.o.().ZoomTool.TrackStyle.Border.Right.Color = Color.FromArgb(168, 168, 168);
			this.O000.o.().ZoomTool.TrackStyle.Border.Right.Width = 1f;
			this.O000.o.().ZoomTool.TrackStyle.Border.RoundRadius.BottomLeft = 3;
			this.O000.o.().ZoomTool.TrackStyle.Border.RoundRadius.BottomRight = 3;
			this.O000.o.().ZoomTool.TrackStyle.Border.RoundRadius.TopLeft = 3;
			this.O000.o.().ZoomTool.TrackStyle.Border.RoundRadius.TopRight = 3;
			this.O000.o.().ZoomTool.TrackStyle.Border.Top.Color = Color.FromArgb(168, 168, 168);
			this.O000.o.().ZoomTool.TrackStyle.Border.Top.Width = 1f;
			this.O000.o.().AllowExternalDrop = true;
			this.O000.o.().CreationProperties = null;
			this.O000.o.().DefaultBackgroundColor = Color.White;
			this.O000.o.().Location = new Point(469, 335);
			this.O000.o.().Name = "WebView21";
			this.O000.o.().Size = new Size(124, 60);
			this.O000.o.().TabIndex = 1;
			this.O000.o.().ZoomFactor = 1.0;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(800, 450);
			base.Controls.Add(this.O000.o.());
			base.Controls.Add(this.O000.o.());
			base.Name = "Form4";
			this.Text = "Form4";
			((ISupportInitialize)this.O000.o.()).EndInit();
			((ISupportInitialize)this.O000.o.()).EndInit();
			((ISupportInitialize)this.O000.o.()).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x0600087E RID: 2174 RVA: 0x0003ACE6 File Offset: 0x00038EE6
		[CompilerGenerated]
		internal virtual C1PdfDocument <<EMPTY_NAME>>()
		{
			return this.o._O0oo0_O.;
		}

		// Token: 0x0600087F RID: 2175 RVA: 0x0003ACEE File Offset: 0x00038EEE
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1PdfDocument A_0)
		{
			this.o._O0oo0_O. = A_0;
		}

		// Token: 0x06000880 RID: 2176 RVA: 0x0003ACF7 File Offset: 0x00038EF7
		[CompilerGenerated]
		internal virtual C1PdfDocumentSource <<EMPTY_NAME>>()
		{
			return this.o._O0oo0_O.;
		}

		// Token: 0x06000881 RID: 2177 RVA: 0x0003ACFF File Offset: 0x00038EFF
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1PdfDocumentSource A_0)
		{
			this.o._O0oo0_O. = A_0;
		}

		// Token: 0x06000882 RID: 2178 RVA: 0x0003AD08 File Offset: 0x00038F08
		[CompilerGenerated]
		internal virtual C1FlexViewerDialog <<EMPTY_NAME>>()
		{
			return this.o._O0oo0_O.;
		}

		// Token: 0x06000883 RID: 2179 RVA: 0x0003AD10 File Offset: 0x00038F10
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1FlexViewerDialog A_0)
		{
			this.o._O0oo0_O. = A_0;
		}

		// Token: 0x06000884 RID: 2180 RVA: 0x0003AD19 File Offset: 0x00038F19
		[CompilerGenerated]
		internal virtual C1Map <<EMPTY_NAME>>()
		{
			return this.o._O0oo0_O.;
		}

		// Token: 0x06000885 RID: 2181 RVA: 0x0003AD21 File Offset: 0x00038F21
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Map A_0)
		{
			this.o._O0oo0_O. = A_0;
		}

		// Token: 0x06000886 RID: 2182 RVA: 0x0003AD2A File Offset: 0x00038F2A
		[CompilerGenerated]
		internal virtual WebView2 <<EMPTY_NAME>>()
		{
			return this.O.0__OO_oOoOoo.;
		}

		// Token: 0x06000887 RID: 2183 RVA: 0x0003AD32 File Offset: 0x00038F32
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(WebView2 A_0)
		{
			this.O.0__OO_oOoOoo. = A_0;
		}

		// Token: 0x040002EE RID: 750
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x040002EF RID: 751
		[CompilerGenerated]
		private C1PdfDocument <<EMPTY_NAME>>;

		// Token: 0x040002F0 RID: 752
		[CompilerGenerated]
		private C1PdfDocumentSource <<EMPTY_NAME>>;

		// Token: 0x040002F1 RID: 753
		[CompilerGenerated]
		private C1FlexViewerDialog <<EMPTY_NAME>>;

		// Token: 0x040002F2 RID: 754
		[CompilerGenerated]
		private C1Map <<EMPTY_NAME>>;

		// Token: 0x040002F3 RID: 755
		[CompilerGenerated]
		private WebView2 <<EMPTY_NAME>>;
	}
}
