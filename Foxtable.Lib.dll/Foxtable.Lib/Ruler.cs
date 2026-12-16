using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200000F RID: 15
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class Ruler : Control
	{
		// Token: 0x06000041 RID: 65 RVA: 0x00002F68 File Offset: 0x00001168
		public Ruler()
		{
			this.Mark = new Label();
			this.BackColor = Color.LightYellow;
			this.Mark.Text = "";
			this.Mark.BackColor = Color.Red;
			this.Mark.AutoSize = false;
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000042 RID: 66 RVA: 0x00002FBD File Offset: 0x000011BD
		// (set) Token: 0x06000043 RID: 67 RVA: 0x00002FC5 File Offset: 0x000011C5
		public bool Vert
		{
			get
			{
				return this.VertValue;
			}
			set
			{
				this.VertValue = value;
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000044 RID: 68 RVA: 0x00002FCE File Offset: 0x000011CE
		// (set) Token: 0x06000045 RID: 69 RVA: 0x00002FD6 File Offset: 0x000011D6
		public int StartValue
		{
			get
			{
				return this._StartValue;
			}
			set
			{
				this._StartValue = value;
			}
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00002FE0 File Offset: 0x000011E0
		protected override void OnPaint(PaintEventArgs e)
		{
			base.OnPaint(e);
			int num;
			int i;
			int j;
			if (this.Vert)
			{
				num = (int)Math.Round((double)e.Graphics.DpiY);
				i = (int)Math.Round((double)num / 2.54 + (double)this.StartValue);
				int num2 = 1;
				while (i < base.ClientSize.Height - 1)
				{
					e.Graphics.DrawLine(SystemPens.ControlDark, 0, i, 20, i);
					if (num2 < 10)
					{
						e.Graphics.DrawString(Conversions.ToString(num2), this.Font, SystemBrushes.ControlDark, 14f, (float)(i + 2));
					}
					else
					{
						e.Graphics.DrawString(Conversions.ToString(num2), this.Font, SystemBrushes.ControlDark, 8f, (float)(i + 2));
					}
					num2++;
					i = (int)Math.Round((double)num / 2.54 * (double)num2 + (double)this.StartValue);
				}
				j = this.StartValue;
				num2 = 0;
				while (j < base.ClientSize.Height - 1)
				{
					if (!(num2 % 10 == 0 & num2 != 0))
					{
						if (num2 % 10 == 5)
						{
							e.Graphics.DrawLine(SystemPens.ControlDark, 0, j, 12, j);
						}
						else
						{
							e.Graphics.DrawLine(SystemPens.ControlDark, 0, j, 5, j);
						}
					}
					num2++;
					j = (int)Math.Round((double)num / 25.4 * (double)num2);
				}
				return;
			}
			num = (int)Math.Round((double)e.Graphics.DpiX);
			i = (int)Math.Round((double)num / 2.54 + (double)this.StartValue);
			int num3 = 1;
			while (i < base.ClientSize.Width - 1)
			{
				e.Graphics.DrawLine(SystemPens.ControlDark, i, 0, i, 20);
				e.Graphics.DrawString(Conversions.ToString(num3), this.Font, SystemBrushes.ControlDark, (float)(i + 2), 10f);
				num3++;
				i = (int)Math.Round((double)num / 2.54 * (double)num3 + (double)this.StartValue);
			}
			j = this.StartValue;
			num3 = 0;
			while (j < base.ClientSize.Width - 1)
			{
				if (!(num3 % 10 == 0 & num3 != 0))
				{
					if (num3 % 10 == 5)
					{
						e.Graphics.DrawLine(SystemPens.ControlDark, j, 0, j, 12);
					}
					else
					{
						e.Graphics.DrawLine(SystemPens.ControlDark, j, 0, j, 5);
					}
				}
				num3++;
				j = (int)Math.Round((double)num / 25.4 * (double)num3 + (double)this.StartValue);
			}
		}

		// Token: 0x06000047 RID: 71 RVA: 0x0000327C File Offset: 0x0000147C
		public void ShowMark()
		{
			Point point = base.PointToClient(Control.MousePosition);
			if (this.Vert)
			{
				this.Mark.Width = base.ClientSize.Width;
				this.Mark.Height = 1;
				this.Mark.Location = new Point(0, point.Y);
			}
			else
			{
				this.Mark.Width = 1;
				this.Mark.Height = base.ClientSize.Height;
				this.Mark.Location = new Point(point.X, 0);
			}
			if (this.Mark.Parent == null)
			{
				base.Controls.Add(this.Mark);
			}
		}

		// Token: 0x0400003A RID: 58
		private bool VertValue;

		// Token: 0x0400003B RID: 59
		private Label Mark;

		// Token: 0x0400003C RID: 60
		private int _StartValue;
	}
}
