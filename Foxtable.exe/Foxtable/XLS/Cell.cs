using System;
using System.Runtime.CompilerServices;
using C1.C1Excel;

namespace Foxtable.XLS
{
	// Token: 0x020004EF RID: 1263
	[o_00__("1160")]
	public class Cell
	{
		// Token: 0x060052FA RID: 21242 RVA: 0x00255A78 File Offset: 0x00253C78
		internal Cell(XLSheet A_0, int A_1, int A_2)
		{
			this.OoO._0_O. = A_0;
			this.oO_o_00.0__o. = A_1;
			this.oo.OOo. = A_2;
			this.oO_o_00.0__o. = A_0[A_1, A_2];
		}

		/// <summary>
		/// 返回或设置单元格的值
		/// </summary>
		// Token: 0x1700120C RID: 4620
		// (get) Token: 0x060052FB RID: 21243 RVA: 0x00255AA4 File Offset: 0x00253CA4
		// (set) Token: 0x060052FC RID: 21244 RVA: 0x00255AD8 File Offset: 0x00253CD8
		public object Value
		{
			get
			{
				object result;
				if (this.oO_o_00.0__o..Value == DBNull.Value)
				{
					result = "";
				}
				else
				{
					result = this.oO_o_00.0__o..Value;
				}
				return result;
			}
			set
			{
				if (value is Picture)
				{
					this.oO_o_00.0__o..Value = ((Picture)value).OoO._0_O.;
					return;
				}
				this.oO_o_00.0__o..Value = RuntimeHelpers.GetObjectValue(value);
			}
		}

		/// <summary>
		/// 只读属性，返回单元格的文本内容
		/// </summary>
		// Token: 0x1700120D RID: 4621
		// (get) Token: 0x060052FD RID: 21245 RVA: 0x00255B0A File Offset: 0x00253D0A
		public string Text
		{
			get
			{
				return this.oO_o_00.0__o..Text;
			}
		}

		/// <summary>
		/// 字符型，设置单元格的超链接
		/// </summary>
		// Token: 0x1700120E RID: 4622
		// (get) Token: 0x060052FE RID: 21246 RVA: 0x00255B17 File Offset: 0x00253D17
		// (set) Token: 0x060052FF RID: 21247 RVA: 0x00255B24 File Offset: 0x00253D24
		public string Hyperlink
		{
			get
			{
				return this.oO_o_00.0__o..Hyperlink;
			}
			set
			{
				this.oO_o_00.0__o..Hyperlink = value;
			}
		}

		/// <summary>
		/// 设置单元格的样式
		/// </summary>
		// Token: 0x1700120F RID: 4623
		// (get) Token: 0x06005300 RID: 21248 RVA: 0x00255B32 File Offset: 0x00253D32
		// (set) Token: 0x06005301 RID: 21249 RVA: 0x00255B44 File Offset: 0x00253D44
		public Style Style
		{
			get
			{
				return new Style(this.oO_o_00.0__o..Style);
			}
			set
			{
				if (value == null)
				{
					this.oO_o_00.0__o..Style = null;
					return;
				}
				this.oO_o_00.0__o..Style = value.o.o0__O_0oO.;
			}
		}

		/// <summary>
		/// 一次性设置单元格的值和样式
		/// </summary>
		/// <param name="Value">值</param>
		/// <param name="Style">样式</param>
		// Token: 0x06005302 RID: 21250 RVA: 0x00255B67 File Offset: 0x00253D67
		public void SetValue(object Value, Style Style)
		{
			this.oO_o_00.0__o..SetValue(RuntimeHelpers.GetObjectValue(Value), Style.o.o0__O_0oO.);
		}

		/// <summary>
		/// 将单元格中的图片保存为文件
		/// </summary>
		/// <param name="FileName"></param>
		// Token: 0x06005303 RID: 21251 RVA: 0x00255B80 File Offset: 0x00253D80
		public bool SaveImage(string FileName)
		{
			int num = this.OoO._0_O..Shapes.Count - 1;
			for (int i = 0; i <= num; i++)
			{
				if (this.OoO._0_O..Shapes[i] is XLPictureShape)
				{
					XLPictureShape xlpictureShape = (XLPictureShape)this.OoO._0_O..Shapes[i];
					if (xlpictureShape.Row == this.oO_o_00.0__o. && xlpictureShape.Column == this.oo.OOo. && xlpictureShape.Image != null)
					{
						if (OO_00oOO.FileSys.FileExists(FileName))
						{
							OO_00oOO.FileSys.DeleteFile(FileName);
						}
						xlpictureShape.Image.Save(FileName, O00O0_oo_.O_._0o_Oo0.(FileName));
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x17001210 RID: 4624
		// (get) Token: 0x06005304 RID: 21252 RVA: 0x00255C36 File Offset: 0x00253E36
		// (set) Token: 0x06005305 RID: 21253 RVA: 0x00255C43 File Offset: 0x00253E43
		public string Formula
		{
			get
			{
				return this.oO_o_00.0__o..Formula;
			}
			set
			{
				this.oO_o_00.0__o..Value = " ";
				this.oO_o_00.0__o..Formula = value.Trim(new char[]
				{
					'='
				}).Trim();
			}
		}

		// Token: 0x04002279 RID: 8825
		private XLSheet <<EMPTY_NAME>>;

		// Token: 0x0400227A RID: 8826
		private XLCell <<EMPTY_NAME>>;

		// Token: 0x0400227B RID: 8827
		private int <<EMPTY_NAME>>;

		// Token: 0x0400227C RID: 8828
		private int <<EMPTY_NAME>>;
	}
}
