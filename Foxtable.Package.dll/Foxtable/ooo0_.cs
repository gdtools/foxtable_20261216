using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.C1Preview;
using C1.C1Preview.Export;
using C1.Win.C1FlexGrid;
using C1.Win.C1Preview;
using Foxtable.My.Resources;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000456 RID: 1110
	internal class ooo0_
	{
		// Token: 0x060049F7 RID: 18935 RVA: 0x001F2BBB File Offset: 0x001F0DBB
		[CompilerGenerated]
		private virtual C1PrintDocument <<EMPTY_NAME>>()
		{
			return this.O0o0.0O_.;
		}

		// Token: 0x060049F8 RID: 18936 RVA: 0x001F2BC4 File Offset: 0x001F0DC4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		private virtual void <<EMPTY_NAME>>(C1PrintDocument A_0)
		{
			PageEventHandler value = new PageEventHandler(this.Oo._O0OooO_oo.);
			C1PrintDocument o0o0.0O_. = this.O0o0.0O_.;
			if (o0o0.0O_. != null)
			{
				o0o0.0O_..PageAdded -= value;
			}
			this.O0o0.0O_. = A_0;
			o0o0.0O_. = this.O0o0.0O_.;
			if (o0o0.0O_. != null)
			{
				o0o0.0O_..PageAdded += value;
			}
		}

		// Token: 0x060049F9 RID: 18937 RVA: 0x001F2C08 File Offset: 0x001F0E08
		internal ooo0_(PrintInfo A_0, bool A_1 = false)
		{
			this.O_0_o_0.0. = null;
			this.O_0_o_0.0. = 0.0;
			this.oO0.0_0ooo. = 0.0;
			this.O00_o_OO_o.0o. = 0.0;
			this.o._Ooo0. = 1.0;
			this.OO0_o_o.o_0. = 0.0;
			this.O0o0.0O_. = 0;
			this.OO0.OOoO_00oO_. = -1;
			this.O_0_o_0.0. = new List<string>();
			try
			{
				this.O_0_o_0.0. = new O\u3002\u3002\u3002\u3002\u3000\u3002\u3000_\u3002\u3002();
				if (A_1)
				{
					this.O_0_o_0.0..Text = "生成进度";
				}
				this.O_0_o_0.0..Show(Main.O0.oOO00.);
				Application.DoEvents();
				this.O_0_o_0.0. = A_0;
				this.O0o0.0O_. = A_0.Table.foxGrid;
				this.oo0Oo_O.O0ooo_.(new C1PrintDocument());
				this.o.__O0o.().DefaultUnit = UnitTypeEnum.Mm;
				if (Operators.CompareString(this.O_0_o_0.0..WaterMark, "", true) > 0)
				{
					Image image = OO_00oOO.GetImage(this.O_0_o_0.0..WaterMark);
					if (image != null)
					{
						RenderImage renderImage = new RenderImage(image);
						renderImage.Style.ImageAlign.AlignHorz = ImageAlignHorzEnum.Center;
						renderImage.Style.ImageAlign.AlignVert = ImageAlignVertEnum.Center;
						this.o.__O0o.().PageLayout.Watermark = renderImage;
					}
				}
				this.O_0_o_0.0. = Graphics.FromHwnd(IntPtr.Zero);
				if (this.O_0_o_0.0..ExtendMemoRow || this.O_0_o_0.0..WrapMemo)
				{
					try
					{
						foreach (object obj in A_0.Table.DataTable.BaseTable.Columns)
						{
							DataColumn dataColumn = (DataColumn)obj;
							if (this.O0o0.0O_..Cols.Contains(dataColumn.ColumnName) && this.O0o0.0O_..Cols[dataColumn.ColumnName].Visible && (dataColumn.DataType == typeof(string) & (dataColumn.MaxLength == -1 | dataColumn.MaxLength > 255)))
							{
								this.O_0_o_0.0..Add(dataColumn.ColumnName);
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
				C1PageSettings pageSettings = this.o.__O0o.().PageLayout.PageSettings;
				pageSettings.PaperKind = this.O0o0.0O_..PrintParameters.PrintDocument.DefaultPageSettings.PaperSize.Kind;
				pageSettings.Landscape = A_0.LandScape;
				if (pageSettings.PaperKind == PaperKind.Custom)
				{
					this.o.__O0o.().PageLayout.PageSettings.Width = A_0.PaperWidth;
					this.o.__O0o.().PageLayout.PageSettings.Height = A_0.PaperHeight;
				}
				pageSettings.LeftMargin = A_0.LeftMargin;
				pageSettings.RightMargin = A_0.RightMargin;
				pageSettings.TopMargin = A_0.TopMargin;
				pageSettings.BottomMargin = A_0.BottomMargin;
				if (Operators.CompareString(A_0.PaperSource, "", true) > 0)
				{
					try
					{
						foreach (object obj2 in pageSettings.PageLayout.PageSettings.ToPageSettings().PrinterSettings.PaperSources)
						{
							PaperSource paperSource = (PaperSource)obj2;
							if (Operators.CompareString(paperSource.SourceName, A_0.PaperSource, true) == 0)
							{
								pageSettings.PaperSourceKind = paperSource.Kind;
							}
						}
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
				this.O_0_o_0.0. = new StringFormat();
				this.O_0_o_0.0..Alignment = StringAlignment.Near;
				this.O_0_o_0.0..LineAlignment = StringAlignment.Near;
				this.O0o0.0O_. = this.O_0_o_0.0..DpiX;
				this.OO0.OOoO_00oO_. = (float)this.O_0_o_0.0..PageSettings.PrinterResolution.X;
				C1PageSettings pageSettings2 = this.o.__O0o.().PageLayout.PageSettings;
				this.oO0.0_0ooo. = pageSettings2.Width.Value - pageSettings2.LeftMargin.Value - pageSettings2.RightMargin.Value;
				this.O_0_o_0.0. = pageSettings2.Height.Value - pageSettings2.TopMargin.Value - pageSettings2.BottomMargin.Value;
				this.O00_o_OO_o.0o. = this.oO0.0_0ooo. - C1.C1Preview.Utils.ConvertUnits(LineDef.Default.Width.Value * 2.0, LineDef.Default.Width.Units, UnitTypeEnum.Mm, this.OO0.OOoO_00oO_., this.OO0.OOoO_00oO_.);
				this.O00_o_OO_o.0o. = C1.C1Preview.Utils.ConvertUnits(this.O00_o_OO_o.0o., UnitTypeEnum.Mm, UnitTypeEnum.Pixel, this.OO0.OOoO_00oO_., this.O0o0.0O_.);
				Color color = this.O0o0.0O_..Styles.Normal.Border.Color;
				BorderStyleEnum style = this.O0o0.0O_..Styles.Normal.Border.Style;
				if (style == BorderStyleEnum.Dotted)
				{
					this.O0o0.0O_. = new LineDef(LineDef.Default.Width, color, DashStyle.Dot);
				}
				else
				{
					this.O0o0.0O_. = new LineDef(LineDef.Default.Width, color, DashStyle.Solid);
				}
				this.Oo.o__.();
				this.O_0_o_0.0..OOoOoO_O._.("创建表格中...");
				Application.DoEvents();
				this.O_.o_OO.();
				this.o0_oO0O0.00_oo.();
				this.o0o__O.oO.();
				this.o00._0.();
				this.O__o00_o.0OO__.();
				if (!this.O_0_o_0.0..OOoOoO_O._.())
				{
					this.Oo._O0OooO_oo.();
				}
				if (this.O_0_o_0.0..OOoOoO_O._.())
				{
					this.O_0_o_0.0..Close();
					this.O_0_o_0.0. = true;
				}
				else
				{
					if (this.O_0_o_0.0..RepeatFixedRows && this.O0o0.0O_..Rows.Fixed > 0)
					{
						this.O_0_o_0.0..RowGroups[0, this.O0o0.0O_..Rows.Fixed].PageHeader = true;
					}
					if (this.O_0_o_0.0..PrintFixedCols && this.O_0_o_0.0..RepeatFixedCols && this.O0o0.0O_..Cols.Fixed > 0)
					{
						this.O_0_o_0.0..ColGroups[0, this.O0o0.0O_..Cols.Fixed].PageHeader = true;
					}
					this.o.__O0o.().Body.Children.Add(this.O_0_o_0.0.);
				}
			}
			catch (Exception a_)
			{
				O0_0_O__.o0OOo__._o.(a_, "");
			}
		}

		// Token: 0x060049FA RID: 18938 RVA: 0x001F32E8 File Offset: 0x001F14E8
		internal void <<EMPTY_NAME>>()
		{
			if (!this.O_0_o_0.0.)
			{
				this.O_0_o_0.0..OOoOoO_O._.("准备生成页面...");
				Application.DoEvents();
				this.o.__O0o.().Generate();
				if (!this.o.__O0o.().Cancel)
				{
					this.O_0_o_0.0..OOoOoO_O._.("准备预览...");
					this.O_0_o_0.0..OOoOoO_O._.().Enabled = false;
					Application.DoEvents();
					C1PrintPreviewDialog c1PrintPreviewDialog = new C1PrintPreviewDialog();
					c1PrintPreviewDialog.PreviewPane.ZoomMode = ZoomModeEnum.ActualSize;
					c1PrintPreviewDialog.ShowInTaskbar = false;
					c1PrintPreviewDialog.Text = "打印预览";
					c1PrintPreviewDialog.Icon = a.OoO.0_Oo.();
					c1PrintPreviewDialog.Document = this.o.__O0o.();
					c1PrintPreviewDialog.WindowState = FormWindowState.Maximized;
					Application.DoEvents();
					c1PrintPreviewDialog.PreviewPane.PrinterSettings = this.O_0_o_0.0..PrinterSettings;
					this.O_0_o_0.0..Close();
					c1PrintPreviewDialog.ShowDialog();
					this.o.__O0o.().Body.Children.Clear();
					this.o.__O0o.().Dispose();
					this.oo0Oo_O.O0ooo_.(null);
					this.O_0_o_0.0..Dispose();
					this.O_0_o_0.0. = null;
					c1PrintPreviewDialog.Dispose();
					this.O_0_o_0.0..Dispose();
					this.O_0_o_0.0. = null;
					GC.Collect();
				}
			}
		}

		// Token: 0x060049FB RID: 18939 RVA: 0x001F341C File Offset: 0x001F161C
		internal void <<EMPTY_NAME>>(string A_0)
		{
			if (!this.O_0_o_0.0.)
			{
				this.O_0_o_0.0..OOoOoO_O._.("准备生成页面...");
				Application.DoEvents();
				this.o.__O0o.().Generate();
				if (!this.o.__O0o.().Cancel)
				{
					this.O_0_o_0.0..OOoOoO_O._.("正在保存...");
					this.O_0_o_0.0..OOoOoO_O._.().Enabled = false;
					Application.DoEvents();
					new PdfExporter
					{
						Document = this.o.__O0o.(),
						ShowOptions = false,
						Preview = false
					}.Export(A_0);
					this.O_0_o_0.0..Close();
					this.o.__O0o.().Body.Children.Clear();
					this.o.__O0o.().Dispose();
					this.oo0Oo_O.O0ooo_.(null);
					this.O_0_o_0.0..Dispose();
					this.O_0_o_0.0. = null;
					this.O_0_o_0.0..Dispose();
					this.O_0_o_0.0. = null;
					GC.Collect();
				}
			}
		}

		// Token: 0x060049FC RID: 18940 RVA: 0x001F350C File Offset: 0x001F170C
		internal void <<EMPTY_NAME>>(string A_0)
		{
			if (!this.O_0_o_0.0.)
			{
				this.O_0_o_0.0..OOoOoO_O._.("准备生成页面...");
				Application.DoEvents();
				this.o.__O0o.().Generate();
				if (!this.o.__O0o.().Cancel)
				{
					this.O_0_o_0.0..OOoOoO_O._.("正在保存...");
					this.O_0_o_0.0..OOoOoO_O._.().Enabled = false;
					Application.DoEvents();
					new HtmlExporter
					{
						Document = this.o.__O0o.(),
						ShowOptions = false,
						Preview = false
					}.Export(A_0);
					this.O_0_o_0.0..Close();
					this.o.__O0o.().Body.Children.Clear();
					this.o.__O0o.().Dispose();
					this.oo0Oo_O.O0ooo_.(null);
					this.O_0_o_0.0..Dispose();
					this.O_0_o_0.0. = null;
					this.O_0_o_0.0..Dispose();
					this.O_0_o_0.0. = null;
					GC.Collect();
				}
			}
		}

		// Token: 0x060049FD RID: 18941 RVA: 0x001F35FC File Offset: 0x001F17FC
		internal void <<EMPTY_NAME>>(PrinterSettings A_0)
		{
			if (!this.O_0_o_0.0.)
			{
				this.O_0_o_0.0..OOoOoO_O._.("准备生成页面...");
				Application.DoEvents();
				this.o.__O0o.().Generate();
				if (!this.o.__O0o.().Cancel)
				{
					this.O_0_o_0.0..Close();
					Application.DoEvents();
					this.o.__O0o.().Print(A_0, true);
					this.o.__O0o.().Body.Children.Clear();
					this.o.__O0o.().Dispose();
					this.oo0Oo_O.O0ooo_.(null);
					this.O_0_o_0.0..Dispose();
					this.O_0_o_0.0. = null;
					this.O_0_o_0.0..Dispose();
					this.O_0_o_0.0. = null;
					GC.Collect();
				}
			}
		}

		// Token: 0x060049FE RID: 18942 RVA: 0x001F36AF File Offset: 0x001F18AF
		internal int <<EMPTY_NAME>>()
		{
			return this.O0o0.0O_.;
		}

		// Token: 0x060049FF RID: 18943 RVA: 0x001F36B7 File Offset: 0x001F18B7
		internal void <<EMPTY_NAME>>(int A_0)
		{
			this.O0o0.0O_. = A_0;
			if (this.O0o0.0O_. % 20 == 0)
			{
				this.O_0_o_0.0..OOoOoO_O._.("已处理数据" + Conversions.ToString(this.O0o0.0O_.) + "行...");
				Application.DoEvents();
			}
		}

		// Token: 0x06004A00 RID: 18944 RVA: 0x001F36F5 File Offset: 0x001F18F5
		public RenderTable <<EMPTY_NAME>>()
		{
			return this.O_0_o_0.0.;
		}

		// Token: 0x06004A01 RID: 18945 RVA: 0x001F3700 File Offset: 0x001F1900
		internal void <<EMPTY_NAME>>()
		{
			this.O_0_o_0.0. = new RenderTable(this.o.__O0o.());
			this.O_0_o_0.0..Height = Unit.Auto;
			if (this.O_0_o_0.0..FitIntoPage || this.O_0_o_0.0..ExtendLastCol)
			{
				this.O_0_o_0.0..Width = new Unit("100%parent");
				this.O_0_o_0.0..SplitHorzBehavior = SplitBehaviorEnum.Never;
			}
			else
			{
				this.O_0_o_0.0..Width = Unit.Auto;
				this.O_0_o_0.0..SplitHorzBehavior = SplitBehaviorEnum.SplitIfNeeded;
			}
			this.O_0_o_0.0..Style.GridLines.All = this.O0o0.0O_.;
			BorderDirEnum direction = this.O0o0.0O_..Styles.Normal.Border.Direction;
			if (direction != BorderDirEnum.Horizontal)
			{
				if (direction == BorderDirEnum.Vertical)
				{
					this.O_0_o_0.0..Style.GridLines.Horz = LineDef.Empty;
				}
			}
			else
			{
				this.O_0_o_0.0..Style.GridLines.Vert = LineDef.Empty;
			}
			CellStyle normal = this.O0o0.0O_..Styles.Normal;
			if ((normal.BackColor.IsEmpty || normal.BackColor.Equals(Color.Transparent)) && !this.o.__O0o.(this.O0o0.0O_..BackColor))
			{
				normal.BackColor = this.O0o0.0O_..BackColor;
			}
			this.Oo._O0OooO_oo.(this.O_0_o_0.0..CellStyle, normal, false);
			this.Oo._O0OooO_oo.(this.O_0_o_0.0..Style, normal, false);
			if (this.O_0_o_0.0..AdjustFontSize)
			{
				this.O_0_o_0.0..CellStyle.Font = new Font(normal.Font.Name, (float)((double)normal.Font.Size / this.o._Ooo0.), normal.Font.Style, normal.Font.Unit);
				this.O_0_o_0.0..Style.Font = new Font(normal.Font.Name, (float)((double)normal.Font.Size / this.o._Ooo0.), normal.Font.Style, normal.Font.Unit);
			}
			else
			{
				this.O_0_o_0.0..CellStyle.Font = (Font)normal.Font.Clone();
				this.O_0_o_0.0..Style.Font = (Font)normal.Font.Clone();
			}
			this.O_0_o_0.0..Style.TextAlignVert = AlignVertEnum.Center;
			this.O_0_o_0.0..CellStyle.TextAlignVert = AlignVertEnum.Center;
			if (this.O0o0.0O_..BackgroundImage != null)
			{
				normal.BackgroundImage = this.O0o0.0O_..BackgroundImage;
				normal.BackgroundImageLayout = ImageAlignEnum.Tile;
			}
			this.O_0_o_0.0..CellStyle.Padding.All = "1pt";
		}

		// Token: 0x06004A02 RID: 18946 RVA: 0x001F39D8 File Offset: 0x001F1BD8
		private void <<EMPTY_NAME>>(Style A_0, CellStyle A_1, bool A_2)
		{
			if (A_0 != null && A_1 != null)
			{
				if (this.O_0_o_0.0..CellStyle.TextColor != A_1.ForeColor && !A_1.ForeColor.IsEmpty && !A_1.ForeColor.Equals(Color.Transparent))
				{
					A_0.TextColor = A_1.ForeColor;
				}
				if (this.O_0_o_0.0..CellStyle.BackColor != A_1.BackColor && !this.o.__O0o.(A_1.BackColor))
				{
					A_0.BackColor = A_1.BackColor;
				}
				if (A_2)
				{
					A_0.FontBold = A_1.Font.Bold;
					A_0.FontItalic = A_1.Font.Italic;
					A_0.FontUnderline = A_1.Font.Underline;
					A_0.FontStrikeout = A_1.Font.Strikeout;
				}
			}
		}

		// Token: 0x06004A03 RID: 18947 RVA: 0x001F3AC8 File Offset: 0x001F1CC8
		private bool <<EMPTY_NAME>>(Color A_0)
		{
			return A_0.Equals(SystemColors.Window) || A_0.Equals(Color.White) || A_0.IsEmpty || A_0.Equals(Color.Transparent);
		}

		// Token: 0x06004A04 RID: 18948 RVA: 0x001F3B2C File Offset: 0x001F1D2C
		private void <<EMPTY_NAME>>()
		{
			this.o._Ooo0. = 1.0;
			bool count = this.O0o0.0O_..Cols.Count != 0;
			int count2 = this.O0o0.0O_..Rows.Count;
			if (count && count2 != 0)
			{
				this.O0o0.0O_..BeginUpdate();
				int width = this.O0o0.0O_..Cols[0].Width;
				this.O0o0.0O_..AutoSizeCols(0, 0, this.O0o0.0O_..Rows.Count - 1, 0, 0, AutoSizeFlags.None);
				if (this.O0o0.0O_..Cols[0].Width > width & (double)this.O0o0.0O_..Cols[0].Width < this.O00_o_OO_o.0o.)
				{
					this.O00_o_OO_o.0o. = this.O0o0.0O_..Cols[0].Width;
				}
				else
				{
					this.O00_o_OO_o.0o. = width;
				}
				this.O0o0.0O_..Cols[0].Width = width;
				this.O0o0.0O_..EndUpdate();
				if (this.O_0_o_0.0..FitIntoPage || this.O_0_o_0.0..ExtendLastCol)
				{
					double num = 0.0;
					try
					{
						foreach (object obj in ((IEnumerable)this.O0o0.0O_..Cols))
						{
							Column column = (Column)obj;
							if (column.Visible && !(column.Index < this.O0o0.0O_..Cols.Fixed & !this.O_0_o_0.0..PrintFixedCols))
							{
								this.OO0.OOoO_00oO_.++;
								if (column.Index == 0)
								{
									num += (double)this.O00_o_OO_o.0o.;
								}
								else
								{
									num += Math.Min(this.O00_o_OO_o.0o., (double)column.WidthDisplay);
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
					num = C1.C1Preview.Utils.ConvertUnits(num, UnitTypeEnum.Pixel, UnitTypeEnum.Mm, this.O0o0.0O_., this.OO0.OOoO_00oO_.);
					this.o._Ooo0. = num / this.oO0.0_0ooo.;
					if (this.o._Ooo0. < 1.0 && this.O_0_o_0.0..ExtendLastCol)
					{
						this.o._Ooo0. = 1.0;
					}
				}
			}
		}

		// Token: 0x06004A05 RID: 18949 RVA: 0x001F3D6C File Offset: 0x001F1F6C
		private RenderText <<EMPTY_NAME>>(string A_0)
		{
			return new RenderText
			{
				Text = this.oo0Oo_O.O0ooo_.(A_0),
				Width = new Unit("100%parent"),
				Height = new Unit("100%parent"),
				Style = 
				{
					TextAlignVert = AlignVertEnum.Center
				},
				X = 0,
				Y = 0
			};
		}

		// Token: 0x06004A06 RID: 18950 RVA: 0x001F3DD0 File Offset: 0x001F1FD0
		private string <<EMPTY_NAME>>(string A_0)
		{
			string result;
			if (string.IsNullOrEmpty(A_0))
			{
				result = "";
			}
			else
			{
				A_0 = ShareLibriay.ReplaceIgnoreCase(A_0, "[Today]", Microsoft.VisualBasic.Strings.Format(DateTime.Today, "yyyy-MM-dd"));
				A_0 = ShareLibriay.ReplaceIgnoreCase(A_0, "[Time]", Microsoft.VisualBasic.Strings.Format(DateTime.Now, "HH:mm:ss"));
				A_0 = ShareLibriay.ReplaceIgnoreCase(A_0, "[ShortTime]", Microsoft.VisualBasic.Strings.Format(DateTime.Now, "HH:mm"));
				A_0 = ShareLibriay.ReplaceIgnoreCase(A_0, "[Year]", DateTime.Today.Year.ToString());
				A_0 = ShareLibriay.ReplaceIgnoreCase(A_0, "[Month]", DateTime.Today.Month.ToString());
				A_0 = ShareLibriay.ReplaceIgnoreCase(A_0, "[Day]", DateTime.Today.Day.ToString());
				A_0 = ShareLibriay.ReplaceIgnoreCase(A_0, "[Hour]", DateTime.Now.Hour.ToString());
				A_0 = ShareLibriay.ReplaceIgnoreCase(A_0, "[Minute]", DateTime.Now.Minute.ToString());
				A_0 = ShareLibriay.ReplaceIgnoreCase(A_0, "[Second]", DateTime.Now.Second.ToString());
				A_0 = ShareLibriay.ReplaceIgnoreCase(A_0, "[WeekDay]", DateTime.Today.DayOfWeek.ToString());
				A_0 = ShareLibriay.ReplaceIgnoreCase(A_0, "[TableName]", this.O_0_o_0.0..Table.DataTable.Name);
				if (Operators.CompareString(this.O_0_o_0.0..Table.DataTable.Caption, "", true) > 0)
				{
					A_0 = ShareLibriay.ReplaceIgnoreCase(A_0, "[TableCaption]", this.O_0_o_0.0..Table.DataTable.Caption);
				}
				else
				{
					A_0 = ShareLibriay.ReplaceIgnoreCase(A_0, "[TableCaption]", this.O_0_o_0.0..Table.DataTable.Name);
				}
				result = A_0;
			}
			return result;
		}

		// Token: 0x06004A07 RID: 18951 RVA: 0x001F3FD8 File Offset: 0x001F21D8
		private void <<EMPTY_NAME>>()
		{
			RenderArea renderArea = new RenderArea();
			if (Operators.CompareString(this.O_0_o_0.0..PageHeader, "", true) > 0)
			{
				RenderArea renderArea2 = new RenderArea();
				renderArea2.Style.Font = this.O_0_o_0.0..PageHeaderFont;
				string[] array = this.O_0_o_0.0..PageHeader.Split(new char[]
				{
					'|'
				});
				if (array.Length > 0 && array[0].Length > 0)
				{
					RenderText renderText = this.Oo._O0OooO_oo.(array[0]);
					renderText.Height = Unit.Auto;
					renderText.Style.TextAlignHorz = AlignHorzEnum.Left;
					if (this.O_0_o_0.0..PageHeaderLine)
					{
						renderText.Style.Borders.Bottom = LineDef.Default;
						renderText.Style.Padding.Bottom = "0.3mm";
					}
					renderArea2.Children.Add(renderText);
				}
				if (array.Length > 1 && array[1].Length > 0)
				{
					RenderText renderText2 = this.Oo._O0OooO_oo.(array[1]);
					renderText2.Height = Unit.Auto;
					renderText2.Style.TextAlignHorz = AlignHorzEnum.Center;
					if (this.O_0_o_0.0..PageHeaderLine)
					{
						renderText2.Style.Borders.Bottom = LineDef.Default;
						renderText2.Style.Padding.Bottom = "0.3mm";
					}
					renderArea2.Children.Add(renderText2);
				}
				if (array.Length > 2 && array[2].Length > 0)
				{
					RenderText renderText3 = this.Oo._O0OooO_oo.(array[2]);
					renderText3.Height = Unit.Auto;
					renderText3.Style.TextAlignHorz = AlignHorzEnum.Right;
					if (this.O_0_o_0.0..PageHeaderLine)
					{
						renderText3.Style.Borders.Bottom = LineDef.Default;
						renderText3.Style.Padding.Bottom = "0.3mm";
					}
					renderArea2.Children.Add(renderText3);
				}
				renderArea.Children.Add(renderArea2);
			}
			if ((Operators.CompareString(this.O_0_o_0.0..Title, "", true) > 0 || Operators.CompareString(this.O_0_o_0.0..SubTitle, "", true) > 0) & this.O_0_o_0.0..PrintTitle)
			{
				RenderText renderText4 = null;
				RenderArea renderArea3 = null;
				if (Operators.CompareString(this.O_0_o_0.0..Title, "", true) > 0)
				{
					renderText4 = this.Oo._O0OooO_oo.(this.O_0_o_0.0..Title);
					renderText4.Style.TextAlignHorz = AlignHorzEnum.Center;
					renderText4.Height = Unit.Auto;
					renderText4.Style.Font = this.O_0_o_0.0..TitleFont;
					renderText4.BreakBefore = BreakEnum.Line;
					renderText4.BreakAfter = BreakEnum.Line;
					if (renderArea.Children.Count > 0)
					{
						renderText4.Y = "prev.bottom";
						renderText4.Style.Spacing.Top = Conversions.ToString(this.O_0_o_0.0..SpaceAfterPagerHeader) + "mm";
					}
					renderText4.Style.Spacing.Bottom = this.O_0_o_0.0..SpaceAfterTitle;
				}
				if (Operators.CompareString(this.O_0_o_0.0..SubTitle, "", true) > 0)
				{
					renderArea3 = new RenderArea();
					renderArea3.Style.Font = this.O_0_o_0.0..SubtitleFont;
					string[] array2 = this.O_0_o_0.0..SubTitle.Split(new char[]
					{
						'|'
					});
					if (array2.Length > 0 && array2[0].Length > 0)
					{
						RenderText renderText5 = this.Oo._O0OooO_oo.(array2[0]);
						renderText5.Height = Unit.Auto;
						renderText5.Style.TextAlignHorz = AlignHorzEnum.Left;
						renderArea3.Children.Add(renderText5);
					}
					if (array2.Length > 1 && array2[1].Length > 0)
					{
						RenderText renderText6 = this.Oo._O0OooO_oo.(array2[1]);
						renderText6.Height = Unit.Auto;
						renderText6.Style.TextAlignHorz = AlignHorzEnum.Center;
						renderArea3.Children.Add(renderText6);
					}
					if (array2.Length > 2 && array2[2].Length > 0)
					{
						RenderText renderText7 = this.Oo._O0OooO_oo.(array2[2]);
						renderText7.Height = Unit.Auto;
						renderText7.Style.TextAlignHorz = AlignHorzEnum.Right;
						renderArea3.Children.Add(renderText7);
					}
					renderArea3.Y = "prev.bottom";
					if (renderArea.Children.Count > 0 && renderText4 == null)
					{
						renderArea3.Style.Spacing.Top = Conversions.ToString(this.O_0_o_0.0..SpaceAfterPagerHeader) + "mm";
					}
					renderArea3.Style.Spacing.Bottom = Conversions.ToString(this.O_0_o_0.0..SpaceAfterSubtitle) + "mm";
				}
				if (this.O_0_o_0.0..OnlyPrintTitleOnFirstPage)
				{
					RenderArea renderArea4 = (RenderArea)renderArea.Clone(false, true);
					if (renderText4 != null)
					{
						renderArea4.Children.Add(renderText4);
					}
					if (renderArea3 != null)
					{
						renderArea4.Children.Add(renderArea3);
					}
					PageLayout pageLayout = this.o.__O0o.().PageLayout.Clone();
					pageLayout.PageSettings = this.o.__O0o.().PageLayout.PageSettings;
					pageLayout.PageHeader = renderArea4;
					this.o.__O0o.().PageLayouts.FirstPage = pageLayout;
					renderArea.Style.Spacing.Bottom = Conversions.ToString(this.O_0_o_0.0..SpaceAfterPagerHeader) + "mm";
				}
				else
				{
					if (renderText4 != null)
					{
						renderArea.Children.Add(renderText4);
					}
					if (renderArea3 != null)
					{
						renderArea.Children.Add(renderArea3);
					}
				}
			}
			else
			{
				renderArea.Style.Spacing.Bottom = Conversions.ToString(this.O_0_o_0.0..SpaceAfterPagerHeader) + "mm";
			}
			if (renderArea.Children.Count > 0)
			{
				this.o.__O0o.().PageLayout.PageHeader = renderArea;
			}
		}

		// Token: 0x06004A08 RID: 18952 RVA: 0x001F45D4 File Offset: 0x001F27D4
		private void <<EMPTY_NAME>>()
		{
			if (Operators.CompareString(this.O_0_o_0.0..PageFooter, "", true) > 0)
			{
				RenderArea renderArea = new RenderArea();
				renderArea.Style.Font = this.O_0_o_0.0..PageFooterFont;
				string[] array = this.O_0_o_0.0..PageFooter.Split(new char[]
				{
					'|'
				});
				if (array.Length > 0 && array[0].Length > 0)
				{
					RenderText renderText = this.Oo._O0OooO_oo.(array[0]);
					renderText.Height = Unit.Auto;
					renderText.Style.TextAlignHorz = AlignHorzEnum.Left;
					if (this.O_0_o_0.0..PageFooterLine)
					{
						renderText.Style.Borders.Top = LineDef.Default;
						renderText.Style.Padding.Top = "0.3mm";
					}
					renderArea.Children.Add(renderText);
				}
				if (array.Length > 1 && array[1].Length > 0)
				{
					RenderText renderText2 = this.Oo._O0OooO_oo.(array[1]);
					renderText2.Height = Unit.Auto;
					renderText2.Style.TextAlignHorz = AlignHorzEnum.Center;
					if (this.O_0_o_0.0..PageFooterLine)
					{
						renderText2.Style.Borders.Top = LineDef.Default;
						renderText2.Style.Padding.Top = "0.3mm";
					}
					renderArea.Children.Add(renderText2);
				}
				if (array.Length > 2 && array[2].Length > 0)
				{
					RenderText renderText3 = this.Oo._O0OooO_oo.(array[2]);
					renderText3.Height = Unit.Auto;
					renderText3.Style.TextAlignHorz = AlignHorzEnum.Right;
					if (this.O_0_o_0.0..PageFooterLine)
					{
						renderText3.Style.Borders.Top = LineDef.Default;
						renderText3.Style.Padding.Top = "0.3mm";
					}
					renderArea.Children.Add(renderText3);
				}
				renderArea.Style.Spacing.Top = Conversions.ToString(this.O_0_o_0.0..SpaceBeforePagerFooter) + "mm";
				this.o.__O0o.().PageLayout.PageFooter = renderArea;
			}
		}

		// Token: 0x06004A09 RID: 18953 RVA: 0x001F47EC File Offset: 0x001F29EC
		private void <<EMPTY_NAME>>()
		{
			this.O_0_o_0.0..Cols.Count = 0;
			int num = 0;
			this.OO0_o_o.o_0. = 0.0;
			try
			{
				foreach (object obj in ((IEnumerable)this.O0o0.0O_..Cols))
				{
					Column column = (Column)obj;
					if (column.Visible && !(column.Index < this.O0o0.0O_..Cols.Fixed & !this.O_0_o_0.0..PrintFixedCols))
					{
						this.o.__O0o.(num, column.Index);
						num++;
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

		// Token: 0x06004A0A RID: 18954 RVA: 0x001F48AC File Offset: 0x001F2AAC
		private TableCol <<EMPTY_NAME>>(int A_0, int A_1)
		{
			TableCol tableCol = this.O_0_o_0.0..Cols[A_0];
			Column column = this.O0o0.0O_..Cols[A_1];
			double num = Math.Min((double)this.O0o0.0O_..Cols[A_1].WidthDisplay, this.O00_o_OO_o.0o.);
			if (A_1 == 0)
			{
				num = (double)this.O00_o_OO_o.0o.;
			}
			num = C1.C1Preview.Utils.ConvertUnits(num, UnitTypeEnum.Pixel, UnitTypeEnum.Mm, this.O0o0.0O_., this.OO0.OOoO_00oO_.);
			if (this.O_0_o_0.0..FitIntoPage || this.O_0_o_0.0..ExtendLastCol)
			{
				num = num / this.oO0.0_0ooo. / this.o._Ooo0. * 100.0;
				if (this.OO0_o_o.o_0. + num > 99.0 || A_0 == this.OO0.OOoO_00oO_.)
				{
					num = Math.Round(100.0 - this.OO0_o_o.o_0., 2);
				}
				this.OO0_o_o.o_0. += num;
				string text = num.ToString() + "%parent.width";
				text = text.Replace(",", ".");
				tableCol.Width = text;
			}
			else
			{
				tableCol.Width = num;
			}
			if (A_1 < this.O0o0.0O_..Cols.Fixed)
			{
				this.Oo._O0OooO_oo.(tableCol.CellStyle, column.StyleFixedDisplay, false);
			}
			if (A_1 > this.O0o0.0O_..Cols.Fixed && this.O_0_o_0.0..Contains(this.O0o0.0O_..Cols[A_1].Name))
			{
				tableCol.CellStyle.Padding.All = "2pt";
			}
			tableCol.Style.TextAlignVert = AlignVertEnum.Center;
			if (A_1 < this.O0o0.0O_..Cols.Fixed)
			{
				tableCol.Style.TextAlignHorz = AlignHorzEnum.Center;
			}
			else
			{
				TextAlignEnum textAlign = column.StyleDisplay.TextAlign;
				if (textAlign != TextAlignEnum.LeftCenter)
				{
					if (textAlign != TextAlignEnum.RightCenter)
					{
						if (textAlign == TextAlignEnum.GeneralCenter)
						{
							tableCol.Style.TextAlignHorz = AlignHorzEnum.Center;
						}
					}
					else
					{
						tableCol.Style.TextAlignHorz = AlignHorzEnum.Right;
					}
				}
				else
				{
					tableCol.Style.TextAlignHorz = AlignHorzEnum.Left;
				}
			}
			return tableCol;
		}

		// Token: 0x06004A0B RID: 18955 RVA: 0x001F4AC4 File Offset: 0x001F2CC4
		private void <<EMPTY_NAME>>()
		{
			this.O_0_o_0.0..Rows.Count = 0;
			int num = 0;
			int num2 = this.O0o0.0O_..Rows.Fixed - 1;
			for (int i = 0; i <= num2; i++)
			{
				Row row = this.O0o0.0O_..Rows[i];
				if (row.Visible)
				{
					this.o.__O0o.(num, row.Index);
					num++;
					if (num % 100 == 0)
					{
						Application.DoEvents();
						if (this.O_0_o_0.0..OOoOoO_O._.())
						{
							this.O_0_o_0.0. = true;
							return;
						}
					}
				}
			}
			int num3 = this.O0o0.0O_..Rows.Fixed;
			int num4 = this.O0o0.0O_..Rows.Count - 1;
			if (this.O_0_o_0.0..OnlySelectedRows)
			{
				num3 = this.O0o0.0O_..Selection.TopRow;
				num4 = this.O0o0.0O_..Selection.BottomRow;
			}
			int num5 = num3;
			int num6 = num4;
			for (int j = num5; j <= num6; j++)
			{
				Row row = this.O0o0.0O_..Rows[j];
				if (row.Visible)
				{
					this.o.__O0o.(num, row.Index);
					num++;
					if (num % 100 == 0)
					{
						Application.DoEvents();
						if (this.O_0_o_0.0..OOoOoO_O._.())
						{
							this.O_0_o_0.0. = true;
							return;
						}
					}
				}
			}
		}

		// Token: 0x06004A0C RID: 18956 RVA: 0x001F4C14 File Offset: 0x001F2E14
		private TableRow <<EMPTY_NAME>>(int A_0, int A_1)
		{
			TableRow tableRow = this.O_0_o_0.0..Rows[A_0];
			Row row = this.O0o0.0O_..Rows[A_1];
			if (A_1 < this.O0o0.0O_..Rows.Fixed)
			{
				this.Oo._O0OooO_oo.(tableRow.CellStyle, row.StyleFixedDisplay, false);
			}
			double num = (double)row.HeightDisplay;
			int num2 = 0;
			if (A_1 >= this.O0o0.0O_..Rows.Fixed && this.O_0_o_0.0..ExtendMemoRow)
			{
				num2 = this.Oo._O0OooO_oo.(A_1);
			}
			if (num >= (double)num2)
			{
				if (this.O_0_o_0.0..FitIntoPage && this.O_0_o_0.0..AdjustFontSize)
				{
					num /= this.o._Ooo0.;
				}
				tableRow.Height = C1.C1Preview.Utils.ConvertUnits(num, UnitTypeEnum.Pixel, UnitTypeEnum.Mm, this.O_0_o_0.0..DpiY, this.OO0.OOoO_00oO_.);
				this.O0o0.0O_..Rows[A_1].UserData = null;
			}
			else
			{
				tableRow.Height = Unit.Auto;
			}
			if (A_1 < this.O0o0.0O_..Rows.Fixed)
			{
				tableRow.Style.GridLines.All = this.O0o0.0O_.;
			}
			return tableRow;
		}

		// Token: 0x06004A0D RID: 18957 RVA: 0x001F4D38 File Offset: 0x001F2F38
		private void <<EMPTY_NAME>>()
		{
			int num = 0;
			int num2 = this.O0o0.0O_..Rows.Fixed - 1;
			for (int i = 0; i <= num2; i++)
			{
				Row row = this.O0o0.0O_..Rows[i];
				if (row.Visible)
				{
					int num3 = 0;
					try
					{
						foreach (object obj in ((IEnumerable)this.O0o0.0O_..Cols))
						{
							Column column = (Column)obj;
							if (column.Visible && !(column.Index < this.O0o0.0O_..Cols.Fixed & !this.O_0_o_0.0..PrintFixedCols))
							{
								this.o_ooOO.oooo.(num, num3, row.Index, column.Index);
								num3++;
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
					num++;
					this.O0o0.0O_.(num);
					if (this.O_0_o_0.0..OOoOoO_O._.())
					{
						this.O_0_o_0.0. = true;
						break;
					}
				}
			}
			int num4 = this.O0o0.0O_..Rows.Fixed;
			int num5 = this.O0o0.0O_..Rows.Count - 1;
			if (this.O_0_o_0.0..OnlySelectedRows)
			{
				num4 = this.O0o0.0O_..Selection.TopRow;
				num5 = this.O0o0.0O_..Selection.BottomRow;
			}
			int num6 = num4;
			int num7 = num5;
			for (int j = num6; j <= num7; j++)
			{
				Row row = this.O0o0.0O_..Rows[j];
				if (row.Visible)
				{
					int num8 = 0;
					try
					{
						foreach (object obj2 in ((IEnumerable)this.O0o0.0O_..Cols))
						{
							Column column2 = (Column)obj2;
							if (column2.Visible && !(column2.Index < this.O0o0.0O_..Cols.Fixed & !this.O_0_o_0.0..PrintFixedCols))
							{
								this.o_ooOO.oooo.(num, num8, row.Index, column2.Index);
								num8++;
							}
						}
					}
					finally
					{
						IEnumerator enumerator2;
						if (enumerator2 is IDisposable)
						{
							(enumerator2 as IDisposable).Dispose();
						}
					}
					num++;
					this.O0o0.0O_.(num);
					if (this.O_0_o_0.0..OOoOoO_O._.())
					{
						this.O_0_o_0.0. = true;
						return;
					}
				}
			}
		}

		// Token: 0x06004A0E RID: 18958 RVA: 0x001F4FAC File Offset: 0x001F31AC
		private bool <<EMPTY_NAME>>(int A_0, int A_1)
		{
			AllowMergingEnum allowMerging = this.O0o0.0O_..AllowMerging;
			bool result;
			if (allowMerging != AllowMergingEnum.None)
			{
				if (allowMerging != AllowMergingEnum.Spill)
				{
					if (allowMerging != AllowMergingEnum.Nodes)
					{
						result = (this.O0o0.0O_..Rows[A_0].AllowMerging || this.O0o0.0O_..Cols[A_1].AllowMerging);
					}
					else
					{
						result = (this.O0o0.0O_..Rows[A_0].IsNode || A_0 < this.O0o0.0O_..Rows.Fixed);
					}
				}
				else
				{
					result = true;
				}
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06004A0F RID: 18959 RVA: 0x001F5040 File Offset: 0x001F3240
		private TableCell <<EMPTY_NAME>>(int A_0, int A_1, int A_2, int A_3)
		{
			TableCell result;
			if (!this.oo0Oo_O.O0ooo_.(A_2, A_3))
			{
				result = this.Oo._O0OooO_oo.(A_0, A_1, A_2, A_3);
			}
			else
			{
				CellRange cellRange = this.O0o0.0O_..oO.O.(A_2, A_3, false);
				while (cellRange.r1 < cellRange.r2)
				{
					if (this.O0o0.0O_..Rows[cellRange.r1].Visible)
					{
						break;
					}
					cellRange.r1++;
				}
				while (cellRange.c1 < cellRange.c2 && !this.O0o0.0O_..Cols[cellRange.c1].Visible)
				{
					cellRange.c1++;
				}
				int num = cellRange.r1 + 1;
				int r = cellRange.r2;
				int num2;
				for (int i = num; i <= r; i++)
				{
					if (!this.O0o0.0O_..Rows[i].Visible)
					{
						num2++;
					}
				}
				int num3 = cellRange.c1 + 1;
				int c = cellRange.c2;
				int num4;
				for (int j = num3; j <= c; j++)
				{
					if (!this.O0o0.0O_..Cols[j].Visible)
					{
						num4++;
					}
				}
				cellRange.r2 -= num2;
				cellRange.c2 -= num4;
				if (cellRange.IsSingleCell)
				{
					result = this.Oo._O0OooO_oo.(A_0, A_1, A_2, A_3);
				}
				else if (A_2 > cellRange.r1)
				{
					result = null;
				}
				else if (A_3 > cellRange.c1)
				{
					result = null;
				}
				else
				{
					TableCell tableCell = this.Oo._O0OooO_oo.(A_0, A_1, A_2, A_3);
					tableCell.SpanCols = Math.Abs(cellRange.c2 - cellRange.c1) + 1;
					tableCell.SpanRows = Math.Abs(cellRange.r2 - cellRange.r1) + 1;
					tableCell.VertSplitBehavior = CellSplitBehaviorEnum.Copy;
					result = tableCell;
				}
			}
			return result;
		}

		// Token: 0x06004A10 RID: 18960 RVA: 0x001F5218 File Offset: 0x001F3418
		private TableCell <<EMPTY_NAME>>(int A_0, int A_1, int A_2, int A_3)
		{
			Image image = null;
			CheckEnum a_ = CheckEnum.None;
			string text = this.O0o0.0O_..GetDataDisplay(A_2, A_3, out image, out a_);
			Image image2 = O0_0_O__.oO.0oO_0O.(this.O0o0.0O_., a_);
			bool flag = false;
			if (image2 != null)
			{
				image = image2;
				text = null;
			}
			CellStyle cellStyle;
			if (A_2 >= this.O0o0.0O_..Rows.Fixed & A_3 >= this.O0o0.0O_..Cols.Fixed)
			{
				cellStyle = this.O0o0.0O_..Cols[A_3].StyleDisplay;
			}
			else
			{
				cellStyle = this.O0o0.0O_..GetCellStyleDisplay(A_2, A_3);
			}
			CellStyle styleDisplay = this.O0o0.0O_..Cols[A_3].StyleDisplay;
			Bitmap bitmap = null;
			if (this.O0o0.0O_..Cols[A_3].WidthDisplay > 0 && this.O0o0.0O_..Rows[A_2].HeightDisplay > 0)
			{
				bitmap = new Bitmap(this.O0o0.0O_..Cols[A_3].WidthDisplay, this.O0o0.0O_..Rows[A_2].HeightDisplay);
				Graphics graphics = Graphics.FromImage(bitmap);
				OwnerDrawCellEventArgs ownerDrawCellEventArgs = new OwnerDrawCellEventArgs(null, graphics, A_2, A_3, null, new Rectangle(0, 0, bitmap.Width, bitmap.Height), text, image);
				this.O0o0.0O_..oO.O.(this.O0o0.0O_., ownerDrawCellEventArgs, this.O_0_o_0.0..ExcuteDrawCell, true, ref flag);
				graphics.Dispose();
				if (Operators.CompareString(ownerDrawCellEventArgs.Text, "", true) > 0 && image2 == null)
				{
					text = ownerDrawCellEventArgs.Text;
				}
				if (Operators.CompareString(text, " ", true) == 0)
				{
					text = "";
				}
				if (ownerDrawCellEventArgs.Image != null)
				{
					image = ownerDrawCellEventArgs.Image;
				}
				if (ownerDrawCellEventArgs.Style != null && this.O_0_o_0.0..EnableStyle)
				{
					cellStyle = ownerDrawCellEventArgs.Style;
				}
				if (A_1 == 0 && A_0 >= this.O0o0.0O_..Rows.Fixed && this.O_0_o_0.0..PrintFixedCols && this.O_0_o_0.0..Renumber)
				{
					text = (A_0 - this.O0o0.0O_..Rows.Fixed + 1).ToString();
				}
			}
			flag = (flag || image != null || image2 != null);
			TableCell tableCell = this.O_0_o_0.0..Cells[A_0, A_1];
			if (A_0 >= this.O0o0.0O_..Rows.Fixed && flag)
			{
				if (image == null)
				{
					tableCell.Style.BackgroundImage = bitmap;
				}
				tableCell.Style.BackgroundImageAlign.AlignVert = ImageAlignVertEnum.Center;
				tableCell.Style.BackgroundImageAlign.AlignHorz = ImageAlignHorzEnum.Center;
				RenderObject renderObject = this.oo0Oo_O.O0ooo_.(A_0, A_1, A_2, A_3, cellStyle, text, image, image2 != null);
				if (renderObject != null)
				{
					renderObject.Style.Parents = tableCell.CellStyle;
					tableCell.RenderObject = renderObject;
				}
			}
			else
			{
				tableCell.Text = text;
				if (cellStyle.BackColor != styleDisplay.BackColor)
				{
					tableCell.Style.BackColor = cellStyle.BackColor;
				}
				if (cellStyle.ForeColor != styleDisplay.ForeColor)
				{
					tableCell.Style.TextColor = cellStyle.ForeColor;
				}
				if (A_2 < this.O0o0.0O_..Rows.Fixed)
				{
					tableCell.Style.TextAlignHorz = AlignHorzEnum.Center;
				}
				else if (cellStyle.TextAlign != styleDisplay.TextAlign)
				{
					TextAlignEnum textAlign = cellStyle.TextAlign;
					if (textAlign != TextAlignEnum.LeftCenter)
					{
						if (textAlign != TextAlignEnum.RightCenter)
						{
							if (textAlign == TextAlignEnum.GeneralCenter)
							{
								tableCell.Style.TextAlignHorz = AlignHorzEnum.Center;
							}
						}
						else
						{
							tableCell.Style.TextAlignHorz = AlignHorzEnum.Right;
						}
					}
					else
					{
						tableCell.Style.TextAlignHorz = AlignHorzEnum.Left;
					}
				}
			}
			return tableCell;
		}

		// Token: 0x06004A11 RID: 18961 RVA: 0x001F55C0 File Offset: 0x001F37C0
		private RenderObject <<EMPTY_NAME>>(int A_0, int A_1, int A_2, int A_3, CellStyle A_4, string A_5, Image A_6, bool A_7)
		{
			RenderObject renderObject = null;
			if (!this.O0o0.0O_..Cols[A_3].ImageAndText)
			{
				A_5 = null;
			}
			bool flag = A_6 != null;
			bool flag2 = !string.IsNullOrEmpty(A_5);
			RenderObject result;
			if (!flag && !flag2)
			{
				result = null;
			}
			else
			{
				if (flag2 && (!flag || A_2 < this.O0o0.0O_..Rows.Fixed))
				{
					RenderText renderText = new RenderText();
					renderText.Text = A_5;
					renderObject = renderText;
					renderText.Style.WordWrap = true;
					if (!this.O_0_o_0.0..Rows[A_0].Height.IsAuto || Operators.CompareString(Conversions.ToString(this.O0o0.0O_..Rows[A_2].UserData), this.O0o0.0O_..Cols[A_3].Name, true) != 0)
					{
						renderText.Height = "parent.height";
						if (A_2 < this.O0o0.0O_..Rows.Fixed)
						{
							TextAlignEnum textAlignFixed = this.O0o0.0O_..Cols[A_3].TextAlignFixed;
							if (textAlignFixed != TextAlignEnum.LeftCenter)
							{
								if (textAlignFixed != TextAlignEnum.RightCenter)
								{
									renderText.Style.TextAlignHorz = AlignHorzEnum.Center;
								}
								else
								{
									renderText.Style.TextAlignHorz = AlignHorzEnum.Right;
								}
							}
							else
							{
								renderText.Style.TextAlignHorz = AlignHorzEnum.Left;
							}
						}
						else
						{
							TextAlignEnum textAlign = this.O0o0.0O_..Cols[A_3].TextAlign;
							if (textAlign != TextAlignEnum.LeftCenter)
							{
								if (textAlign != TextAlignEnum.CenterCenter)
								{
									if (textAlign != TextAlignEnum.RightCenter)
									{
										if (Versioned.IsNumeric(A_5))
										{
											renderText.Style.TextAlignHorz = AlignHorzEnum.Right;
										}
										else
										{
											renderText.Style.TextAlignHorz = AlignHorzEnum.Left;
										}
									}
									else
									{
										renderText.Style.TextAlignHorz = AlignHorzEnum.Right;
									}
								}
								else
								{
									renderText.Style.TextAlignHorz = AlignHorzEnum.Center;
								}
							}
							else
							{
								renderText.Style.TextAlignHorz = AlignHorzEnum.Left;
							}
						}
						if (renderText.Style.TextAlignHorz == AlignHorzEnum.Left)
						{
							renderText.Style.Spacing.Left = (double)(2f / this.O0o0.0O_.) * 25.4;
						}
						else if (renderText.Style.TextAlignHorz == AlignHorzEnum.Right)
						{
							renderText.Style.Spacing.Right = (double)(2f / this.O0o0.0O_.) * 25.4;
						}
						if (A_2 < this.O0o0.0O_..Rows.Fixed)
						{
						}
					}
				}
				else if (flag)
				{
					RenderImage renderImage = new RenderImage(A_6);
					if (A_7)
					{
						renderImage.Style.ImageAlign.AlignHorz = ImageAlignHorzEnum.Center;
					}
					else
					{
						renderImage.Style.ImageAlign.AlignHorz = ImageAlignHorzEnum.Left;
					}
					renderImage.Style.ImageAlign.AlignVert = ImageAlignVertEnum.Center;
					renderImage.Style.ImageAlign.StretchHorz = false;
					renderImage.Style.ImageAlign.StretchVert = false;
					renderImage.Style.Spacing.Left = (double)(2f / this.O0o0.0O_.) * 25.4;
					renderImage.Style.Spacing.Right = (double)(2f / this.O0o0.0O_.) * 25.4;
					renderImage.Height = "parent.height";
					if (flag2)
					{
						RenderArea renderArea = new RenderArea();
						renderArea.Height = "parent.height";
						renderArea.Stacking = StackingRulesEnum.BlockLeftToRight;
						RenderText renderText = new RenderText();
						renderText.Height = "parent.height";
						renderText.Text = A_5;
						renderArea.Children.Add(renderImage);
						renderArea.Children.Add(renderText);
						renderObject = renderArea;
					}
					else
					{
						renderObject = renderImage;
					}
				}
				if (renderObject != null && A_4 != null)
				{
					this.Oo._O0OooO_oo.(renderObject.Style, A_4, true);
				}
				result = renderObject;
			}
			return result;
		}

		// Token: 0x06004A12 RID: 18962 RVA: 0x001F5978 File Offset: 0x001F3B78
		private int <<EMPTY_NAME>>(int A_0)
		{
			int num = 0;
			try
			{
				foreach (object obj in ((IEnumerable)this.O0o0.0O_..Cols))
				{
					Column column = (Column)obj;
					if (column.Index >= this.O0o0.0O_..Cols.Fixed && this.O_0_o_0.0..Contains(column.Name))
					{
						int a_ = (int)Math.Round(Math.Min((double)column.WidthDisplay, this.O00_o_OO_o.0o.) - C1.C1Preview.Utils.ConvertUnits(2.0, UnitTypeEnum.Point, UnitTypeEnum.Pixel, this.OO0.OOoO_00oO_., this.O0o0.0O_.));
						string dataDisplay = this.O0o0.0O_..GetDataDisplay(A_0, column.Name);
						int num2 = this.o.__O0o.(dataDisplay, this.O0o0.0O_..Font, a_) + 2;
						if (num2 > num)
						{
							num = num2;
							this.O0o0.0O_..Rows[A_0].UserData = column.Name;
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
			return num;
		}

		// Token: 0x06004A13 RID: 18963 RVA: 0x001F5A94 File Offset: 0x001F3C94
		private int <<EMPTY_NAME>>(string A_0, Font A_1, int A_2)
		{
			SizeF layoutArea = new SizeF((float)A_2, 0f);
			return (int)Math.Round((double)this.O_0_o_0.0..MeasureString(A_0, A_1, layoutArea, this.O_0_o_0.0.).Height);
		}

		// Token: 0x06004A14 RID: 18964 RVA: 0x001F5AD4 File Offset: 0x001F3CD4
		private void <<EMPTY_NAME>>(C1PrintDocument A_0, PageEventArgs A_1)
		{
			this.O_0_o_0.0..OOoOoO_O._.("正在生成第" + Conversions.ToString(this.o.__O0o.().Pages.Count) + "页...");
			Application.DoEvents();
			if (this.O_0_o_0.0..OOoOoO_O._.())
			{
				this.o.__O0o.().Cancel = true;
			}
		}

		// Token: 0x04001E52 RID: 7762
		private PrintInfo <<EMPTY_NAME>>;

		// Token: 0x04001E53 RID: 7763
		private oO0__0Oo0 <<EMPTY_NAME>>;

		// Token: 0x04001E54 RID: 7764
		[CompilerGenerated]
		private C1PrintDocument <<EMPTY_NAME>>;

		// Token: 0x04001E55 RID: 7765
		private RenderTable <<EMPTY_NAME>>;

		// Token: 0x04001E56 RID: 7766
		private float <<EMPTY_NAME>>;

		// Token: 0x04001E57 RID: 7767
		private float <<EMPTY_NAME>>;

		// Token: 0x04001E58 RID: 7768
		private StringFormat <<EMPTY_NAME>>;

		// Token: 0x04001E59 RID: 7769
		private double <<EMPTY_NAME>>;

		// Token: 0x04001E5A RID: 7770
		private double <<EMPTY_NAME>>;

		// Token: 0x04001E5B RID: 7771
		private double <<EMPTY_NAME>>;

		// Token: 0x04001E5C RID: 7772
		private double <<EMPTY_NAME>>;

		// Token: 0x04001E5D RID: 7773
		private double <<EMPTY_NAME>>;

		// Token: 0x04001E5E RID: 7774
		private int <<EMPTY_NAME>>;

		// Token: 0x04001E5F RID: 7775
		private Graphics <<EMPTY_NAME>>;

		// Token: 0x04001E60 RID: 7776
		private int <<EMPTY_NAME>>;

		// Token: 0x04001E61 RID: 7777
		private int <<EMPTY_NAME>>;

		// Token: 0x04001E62 RID: 7778
		private LineDef <<EMPTY_NAME>>;

		// Token: 0x04001E63 RID: 7779
		private List<string> <<EMPTY_NAME>>;

		// Token: 0x04001E64 RID: 7780
		private O\u3002\u3002\u3002\u3002\u3000\u3002\u3000_\u3002\u3002 <<EMPTY_NAME>>;

		// Token: 0x04001E65 RID: 7781
		private bool <<EMPTY_NAME>>;
	}
}
