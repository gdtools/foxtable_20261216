using System;
using System.Drawing;
using System.Runtime.InteropServices;
using C1.Win.C1Chart;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.WinForm
{
	// Token: 0x02000504 RID: 1284
	[ComVisible(true)]
	public class ChartSerialCollection
	{
		// Token: 0x06005364 RID: 21348 RVA: 0x0021E027 File Offset: 0x0021C227
		public ChartSerialCollection(ChartDataSeriesCollection A_0, C1Chart A_1)
		{
			this.O0_.o. = A_0;
			this.O0_.o. = A_1;
		}

		// Token: 0x17001383 RID: 4995
		public ChartSeries this[int Index]
		{
			get
			{
				return new ChartSeries(this.O0_.o.[Index]);
			}
		}

		// Token: 0x06005366 RID: 21350 RVA: 0x0021E050 File Offset: 0x0021C250
		public ChartSeries Add()
		{
			ChartDataSeries chartDataSeries = this.O0_.o..AddNewSeries();
			chartDataSeries.Histogram.IntervalCreationMethod = IntervalMethodEnum.SemiAutomatic;
			chartDataSeries.DataLabel.Compass = LabelCompassEnum.Auto;
			chartDataSeries.DataLabel.Visible = true;
			return new ChartSeries(chartDataSeries);
		}

		// Token: 0x06005367 RID: 21351 RVA: 0x0021E094 File Offset: 0x0021C294
		public void Clear()
		{
			this.O0_.o..RemoveAll();
		}

		// Token: 0x06005368 RID: 21352 RVA: 0x0021E0A1 File Offset: 0x0021C2A1
		public void Remove(ChartSeries Series)
		{
			this.O0_.o..Remove(Series.BaseSeries);
		}

		// Token: 0x06005369 RID: 21353 RVA: 0x0021E0B4 File Offset: 0x0021C2B4
		public void RemoveAt(int Index)
		{
			this.O0_.o..RemoveAt(Index);
		}

		// Token: 0x17001384 RID: 4996
		// (get) Token: 0x0600536A RID: 21354 RVA: 0x0021E0C2 File Offset: 0x0021C2C2
		public int Count
		{
			get
			{
				return this.O0_.o..Count;
			}
		}

		// Token: 0x0600536B RID: 21355 RVA: 0x0021E0D0 File Offset: 0x0021C2D0
		public void AddGanttSeries(string taskName, DateTime startTime, DateTime endTime)
		{
			ChartDataSeries chartDataSeries = this.O0_.o..AddNewSeries();
			chartDataSeries.Label = taskName;
			chartDataSeries.Y.CopyDataIn(new DateTime[]
			{
				startTime
			});
			chartDataSeries.Y1.CopyDataIn(new DateTime[]
			{
				endTime
			});
		}

		// Token: 0x0600536C RID: 21356 RVA: 0x0021E124 File Offset: 0x0021C324
		public void AddGanttSeries(string taskName, DateTime[] startTimes, DateTime[] endTimes)
		{
			ChartDataSeries chartDataSeries = this.O0_.o..AddNewSeries();
			chartDataSeries.Label = taskName;
			chartDataSeries.Y.CopyDataIn(startTimes);
			chartDataSeries.Y1.CopyDataIn(endTimes);
		}

		// Token: 0x0600536D RID: 21357 RVA: 0x0021E154 File Offset: 0x0021C354
		public void AddGanttLabels(string FormatString)
		{
			ChartLabels chartLabels = this.O0_.o..ChartLabels;
			chartLabels.DefaultLabelStyle.BackColor = Color.Transparent;
			chartLabels.DefaultLabelStyle.GradientStyle = GradientStyleEnum.None;
			chartLabels.DefaultLabelStyle.ForeColor = Color.Azure;
			chartLabels.DefaultLabelStyle.HorizontalAlignment = AlignHorzEnum.Far;
			LabelsCollection labelsCollection = chartLabels.LabelsCollection;
			labelsCollection.Clear();
			int count = this.O0_.o..Count;
			int num = this.O0_.o..Count - 1;
			for (int i = 0; i <= num; i++)
			{
				ChartDataSeries chartDataSeries = this.O0_.o.[i];
				int num2 = chartDataSeries.Length - 1;
				for (int j = 0; j <= num2; j++)
				{
					Label label = labelsCollection.AddNewLabel();
					DateTime dateTime = Conversions.ToDate(chartDataSeries.Y[j]);
					DateTime dateTime2 = Conversions.ToDate(chartDataSeries.Y1[j]);
					label.Text = dateTime.ToString(FormatString) + "-" + dateTime2.ToString(FormatString);
					label.AttachMethod = AttachMethodEnum.DataIndex;
					label.AttachMethodData.GroupIndex = 0;
					label.AttachMethodData.SeriesIndex = i;
					label.AttachMethodData.PointIndex = j;
					label.Compass = LabelCompassEnum.West;
					label.Offset = 0;
					label.Visible = true;
				}
			}
		}

		// Token: 0x040021D4 RID: 8660
		private ChartDataSeriesCollection <<EMPTY_NAME>>;

		// Token: 0x040021D5 RID: 8661
		private C1Chart <<EMPTY_NAME>>;
	}
}
