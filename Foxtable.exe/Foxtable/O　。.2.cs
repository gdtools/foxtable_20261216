using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1FlexGrid;
using C1.Win.C1FlexGrid.Util.BaseControls;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000197 RID: 407
	internal partial class O\u3000\u3002 : Form
	{
		// Token: 0x0600133F RID: 4927 RVA: 0x00083FD9 File Offset: 0x000821D9
		[CompilerGenerated]
		private virtual o_0_o <<EMPTY_NAME>>()
		{
			return this.o__.o000_0_.;
		}

		// Token: 0x06001340 RID: 4928 RVA: 0x00083FE4 File Offset: 0x000821E4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		private virtual void <<EMPTY_NAME>>(o_0_o A_0)
		{
			MouseEventHandler value = new MouseEventHandler(this.o__.o000_0_.);
			o_0_o o_0_o = this.o__.o000_0_.;
			if (o_0_o != null)
			{
				o_0_o.MouseClick -= value;
			}
			this.o__.o000_0_. = A_0;
			o_0_o = this.o__.o000_0_.;
			if (o_0_o != null)
			{
				o_0_o.MouseClick += value;
			}
		}

		// Token: 0x06001341 RID: 4929 RVA: 0x00084028 File Offset: 0x00082228
		public O\u3000\u3002(f4 A_0)
		{
			base.Deactivate += this.oo_0oOo0.0__.;
			this.o__.o000_0_.(new o_0_o());
			this.o__.o000_0_. = new Dictionary<string, string>();
			this.o__.o000_0_. = A_0;
			this.Text = "";
			base.ControlBox = false;
			base.Controls.Add(this.o__.o000_0_.());
			base.TopMost = true;
			base.FormBorderStyle = FormBorderStyle.None;
			base.StartPosition = FormStartPosition.Manual;
			base.ShowInTaskbar = false;
			this.o__.o000_0_.().Dock = DockStyle.Fill;
			this.o__.o000_0_.().Styles.Normal.Border.Style = C1.Win.C1FlexGrid.BorderStyleEnum.None;
			this.o__.o000_0_.().Styles.EmptyArea.Border.Style = C1.Win.C1FlexGrid.BorderStyleEnum.None;
			this.o__.o000_0_.().Styles.EmptyArea.BackColor = this.o__.o000_0_.().Styles.Normal.BackColor;
			this.o__.o000_0_.().Styles.Normal.ImageAlign = ImageAlignEnum.CenterCenter;
			this.o__.o000_0_.().Rows.Count = 0;
			this.o__.o000_0_.().Cols.Count = 9;
			this.o__.o000_0_.().Rows.Fixed = 0;
			this.o__.o000_0_.().Cols.Fixed = 0;
			this.o__.o000_0_.().SelectionMode = SelectionModeEnum.Cell;
			this.o__.o000_0_.().HighLight = HighLightEnum.Never;
			this.o__.o000_0_.().BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.XpThemes;
			this.o__.o000_0_.().AllowEditing = false;
			try
			{
				foreach (string text in OO_00oOO.FileSys.GetFiles(O00O0_oo_.Ooo_Oo.O0ooO.() + "faces"))
				{
					Image image = OO_00oOO.GetImage(text);
					int num2;
					int num = num2 / 9;
					int num3 = num2 % 9;
					if (this.o__.o000_0_.().Rows.Count < num + 1)
					{
						this.o__.o000_0_.().Rows.Count = this.o__.o000_0_.().Rows.Count + 1;
					}
					this.o__.o000_0_.().SetCellImage(num, num3, image);
					this.o__.o000_0_..Add(Conversions.ToString(num) + "," + Conversions.ToString(num3), OO_00oOO.FileSys.GetName(text));
					num2++;
				}
			}
			finally
			{
				IEnumerator<string> enumerator;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
			}
			int num4 = this.o__.o000_0_.().Cols.Count - 1;
			for (int i = 0; i <= num4; i++)
			{
				this.o__.o000_0_.().AutoSizeCol(i);
				this.o__.o000_0_.().Cols[i].ImageAndText = false;
			}
			int num5 = this.o__.o000_0_.().Rows.Count - 1;
			for (int j = 0; j <= num5; j++)
			{
				this.o__.o000_0_.().AutoSizeRow(j);
			}
			base.Width = this.o__.o000_0_.().Cols[this.o__.o000_0_.().Cols.Count - 1].Left + this.o__.o000_0_.().Cols[this.o__.o000_0_.().Cols.Count - 1].Width + 3;
			base.Height = this.o__.o000_0_.().Rows[this.o__.o000_0_.().Rows.Count - 1].Top + this.o__.o000_0_.().Rows[this.o__.o000_0_.().Rows.Count - 1].Height + 6;
			this.o__.o000_0_.().ScrollBars = ScrollBars.None;
		}

		// Token: 0x06001342 RID: 4930 RVA: 0x000843B8 File Offset: 0x000825B8
		private void <<EMPTY_NAME>>(object A_0, MouseEventArgs A_1)
		{
			base.Hide();
			string key = Conversions.ToString(this.o__.o000_0_.().Row) + "," + Conversions.ToString(this.o__.o000_0_.().Col);
			if (this.o__.o000_0_..ContainsKey(key))
			{
				this.o__.o000_0_..OOO.000o0O.(this.o__.o000_0_.[key]);
			}
		}

		// Token: 0x06001343 RID: 4931 RVA: 0x0008441B File Offset: 0x0008261B
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			base.Hide();
		}

		// Token: 0x04000780 RID: 1920
		[CompilerGenerated]
		private o_0_o <<EMPTY_NAME>>;

		// Token: 0x04000781 RID: 1921
		private f4 <<EMPTY_NAME>>;

		// Token: 0x04000782 RID: 1922
		private Dictionary<string, string> <<EMPTY_NAME>>;
	}
}
