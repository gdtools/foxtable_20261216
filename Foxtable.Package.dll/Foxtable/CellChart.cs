using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.Sparkline;
using Microsoft.VisualBasic;

namespace Foxtable
{
	// Token: 0x02000084 RID: 132
	[EditorBrowsable(EditorBrowsableState.Never)]
	[o_00__("3740")]
	public class CellChart : C1Sparkline
	{
		// Token: 0x060004A9 RID: 1193 RVA: 0x0001B543 File Offset: 0x00019743
		public CellChart()
		{
			this.Values = new List<double>();
			this.MarkerLineColor = this.AxisColor;
			this.MarkerLineWeight = 1f;
			this.o_O.O0. = double.MinValue;
			this.Space = 1;
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x060004AA RID: 1194 RVA: 0x0001B583 File Offset: 0x00019783
		// (set) Token: 0x060004AB RID: 1195 RVA: 0x0001B58B File Offset: 0x0001978B
		public List<double> Values { get; set; }

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x060004AC RID: 1196 RVA: 0x0001B594 File Offset: 0x00019794
		// (set) Token: 0x060004AD RID: 1197 RVA: 0x0001B59C File Offset: 0x0001979C
		public double MarkerLineValue { get; set; }

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x060004AE RID: 1198 RVA: 0x0001B5A5 File Offset: 0x000197A5
		// (set) Token: 0x060004AF RID: 1199 RVA: 0x0001B5AD File Offset: 0x000197AD
		public Color MarkerLineColor { get; set; }

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x060004B0 RID: 1200 RVA: 0x0001B5B6 File Offset: 0x000197B6
		// (set) Token: 0x060004B1 RID: 1201 RVA: 0x0001B5BE File Offset: 0x000197BE
		public float MarkerLineWeight { get; set; }

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x060004B2 RID: 1202 RVA: 0x0001B5C7 File Offset: 0x000197C7
		// (set) Token: 0x060004B3 RID: 1203 RVA: 0x0001B5CF File Offset: 0x000197CF
		[o_00__("3754")]
		public double StartingValue
		{
			get
			{
				return this.o_O.O0.;
			}
			set
			{
				this.o_O.O0. = value;
			}
		}

		// Token: 0x060004B4 RID: 1204 RVA: 0x0001B5D8 File Offset: 0x000197D8
		[o_00__("3741")]
		public void AddValues(IEnumerable<object> values)
		{
			try
			{
				foreach (object obj in values)
				{
					object objectValue = RuntimeHelpers.GetObjectValue(obj);
					this.Values.Add(Conversion.Val(RuntimeHelpers.GetObjectValue(objectValue)));
				}
			}
			finally
			{
				IEnumerator<object> enumerator;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
			}
		}

		// Token: 0x060004B5 RID: 1205 RVA: 0x0001B634 File Offset: 0x00019834
		[o_00__("3741")]
		public void AddValues(params object[] values)
		{
			checked
			{
				for (int i = 0; i < values.Length; i++)
				{
					object objectValue = RuntimeHelpers.GetObjectValue(values[i]);
					if (objectValue is IEnumerable<object>)
					{
						this.AddValues((IEnumerable<object>)objectValue);
					}
					else
					{
						this.Values.Add(Conversion.Val(RuntimeHelpers.GetObjectValue(objectValue)));
					}
				}
			}
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x060004B6 RID: 1206 RVA: 0x0001B686 File Offset: 0x00019886
		// (set) Token: 0x060004B7 RID: 1207 RVA: 0x0001B693 File Offset: 0x00019893
		public Color AxisColor
		{
			get
			{
				return base.Styles.AxisColor;
			}
			set
			{
				base.Styles.AxisColor = value;
			}
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x060004B8 RID: 1208 RVA: 0x0001B6A1 File Offset: 0x000198A1
		// (set) Token: 0x060004B9 RID: 1209 RVA: 0x0001B6AE File Offset: 0x000198AE
		public int BarDistance
		{
			get
			{
				return base.Styles.BarDistance;
			}
			set
			{
				base.Styles.BarDistance = value;
			}
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x060004BA RID: 1210 RVA: 0x0001B6BC File Offset: 0x000198BC
		// (set) Token: 0x060004BB RID: 1211 RVA: 0x0001B6C9 File Offset: 0x000198C9
		public Color FirstMarkerColor
		{
			get
			{
				return base.Styles.FirstMarkerColor;
			}
			set
			{
				base.Styles.FirstMarkerColor = value;
			}
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x060004BC RID: 1212 RVA: 0x0001B6D7 File Offset: 0x000198D7
		// (set) Token: 0x060004BD RID: 1213 RVA: 0x0001B6E4 File Offset: 0x000198E4
		public Color HighMarkerColor
		{
			get
			{
				return base.Styles.HighMarkerColor;
			}
			set
			{
				base.Styles.HighMarkerColor = value;
			}
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x060004BE RID: 1214 RVA: 0x0001B6F2 File Offset: 0x000198F2
		// (set) Token: 0x060004BF RID: 1215 RVA: 0x0001B6FF File Offset: 0x000198FF
		public Color LastMarkerColor
		{
			get
			{
				return base.Styles.LastMarkerColor;
			}
			set
			{
				base.Styles.LastMarkerColor = value;
			}
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x060004C0 RID: 1216 RVA: 0x0001B70D File Offset: 0x0001990D
		// (set) Token: 0x060004C1 RID: 1217 RVA: 0x0001B71A File Offset: 0x0001991A
		public Color LowMarkerColor
		{
			get
			{
				return base.Styles.LowMarkerColor;
			}
			set
			{
				base.Styles.LowMarkerColor = value;
			}
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x060004C2 RID: 1218 RVA: 0x0001B728 File Offset: 0x00019928
		// (set) Token: 0x060004C3 RID: 1219 RVA: 0x0001B735 File Offset: 0x00019935
		public Color MarkersColor
		{
			get
			{
				return base.Styles.MarkersColor;
			}
			set
			{
				base.Styles.MarkersColor = value;
			}
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x060004C4 RID: 1220 RVA: 0x0001B743 File Offset: 0x00019943
		// (set) Token: 0x060004C5 RID: 1221 RVA: 0x0001B750 File Offset: 0x00019950
		public Color NegativeColor
		{
			get
			{
				return base.Styles.NegativeColor;
			}
			set
			{
				base.Styles.NegativeColor = value;
			}
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x060004C6 RID: 1222 RVA: 0x0001B75E File Offset: 0x0001995E
		// (set) Token: 0x060004C7 RID: 1223 RVA: 0x0001B76B File Offset: 0x0001996B
		public Color SeriesColor
		{
			get
			{
				return base.Styles.SeriesColor;
			}
			set
			{
				base.Styles.SeriesColor = value;
			}
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x060004C8 RID: 1224 RVA: 0x0001B779 File Offset: 0x00019979
		// (set) Token: 0x060004C9 RID: 1225 RVA: 0x0001B786 File Offset: 0x00019986
		public double LineWeight
		{
			get
			{
				return base.Styles.LineWeight;
			}
			set
			{
				base.Styles.LineWeight = value;
			}
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x060004CA RID: 1226 RVA: 0x0001B794 File Offset: 0x00019994
		// (set) Token: 0x060004CB RID: 1227 RVA: 0x0001B79C File Offset: 0x0001999C
		public SparklineType ChartType
		{
			get
			{
				return base.SparklineType;
			}
			set
			{
				base.SparklineType = value;
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x060004CC RID: 1228 RVA: 0x0001B7A5 File Offset: 0x000199A5
		// (set) Token: 0x060004CD RID: 1229 RVA: 0x0001B7AD File Offset: 0x000199AD
		public int Space { get; set; }

		// Token: 0x060004CE RID: 1230 RVA: 0x0001B7B8 File Offset: 0x000199B8
		protected virtual void <<EMPTY_NAME>>(PaintEventArgs A_0)
		{
			base.OnPaint(A_0);
			if (this.MarkerLineValue != 0.0 && this.Values.Count > 1)
			{
				Pen pen;
				if (this.MarkerLineColor.A == 255)
				{
					pen = new Pen(Color.FromArgb(168, (int)this.MarkerLineColor.R, (int)this.MarkerLineColor.G, (int)this.MarkerLineColor.B));
				}
				else
				{
					pen = new Pen(this.MarkerLineColor);
				}
				pen.DashStyle = DashStyle.Dot;
				pen.Width = this.MarkerLineWeight;
				double num = double.MinValue;
				double num2 = double.MaxValue;
				try
				{
					foreach (double num3 in this.Values)
					{
						double num4 = num3;
						if (num4 > num)
						{
							num = num4;
						}
						if (num4 < num2)
						{
							num2 = num4;
						}
					}
				}
				finally
				{
					List<double>.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
				if (this.MarkerLineValue >= num2 && this.MarkerLineValue <= num && num > num2)
				{
					double num5 = (double)(A_0.ClipRectangle.Height - 6) / (num - num2) * (this.MarkerLineValue - num2) + 3.0;
					num5 = (double)A_0.ClipRectangle.Height - num5;
					if (this.ChartType == SparklineType.Column)
					{
						num5 = Math.Min(num5, (double)(A_0.ClipRectangle.Height - 4));
					}
					A_0.Graphics.DrawLine(pen, new PointF(1f, (float)num5), new PointF((float)A_0.ClipRectangle.Width, (float)num5));
				}
			}
		}

		// Token: 0x040000FC RID: 252
		[CompilerGenerated]
		private List<double> <<EMPTY_NAME>>;

		// Token: 0x040000FD RID: 253
		[CompilerGenerated]
		private double <<EMPTY_NAME>>;

		// Token: 0x040000FE RID: 254
		[CompilerGenerated]
		private Color <<EMPTY_NAME>>;

		// Token: 0x040000FF RID: 255
		[CompilerGenerated]
		private float <<EMPTY_NAME>>;

		// Token: 0x04000100 RID: 256
		private double <<EMPTY_NAME>>;

		// Token: 0x04000101 RID: 257
		[CompilerGenerated]
		private int <<EMPTY_NAME>>;
	}
}
