using System;
using System.Runtime.CompilerServices;
using C1.C1Excel;

namespace Foxtable.XLS
{
	// Token: 0x020004DC RID: 1244
	[o_00__("1160")]
	public class Cell
	{
		// Token: 0x06005010 RID: 20496 RVA: 0x00218BC0 File Offset: 0x00216DC0
		internal Cell(XLSheet A_0, int A_1, int A_2)
		{
			this.OoO._0_O. = A_0;
			this.oO_o_00.0__o. = A_1;
			this.oo.OOo. = A_2;
			this.oO_o_00.0__o. = A_0[A_1, A_2];
		}

		// Token: 0x17001207 RID: 4615
		// (get) Token: 0x06005011 RID: 20497 RVA: 0x00218BEC File Offset: 0x00216DEC
		// (set) Token: 0x06005012 RID: 20498 RVA: 0x00218C20 File Offset: 0x00216E20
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

		// Token: 0x17001208 RID: 4616
		// (get) Token: 0x06005013 RID: 20499 RVA: 0x00218C52 File Offset: 0x00216E52
		public string Text
		{
			get
			{
				return this.oO_o_00.0__o..Text;
			}
		}

		// Token: 0x17001209 RID: 4617
		// (get) Token: 0x06005014 RID: 20500 RVA: 0x00218C5F File Offset: 0x00216E5F
		// (set) Token: 0x06005015 RID: 20501 RVA: 0x00218C6C File Offset: 0x00216E6C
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

		// Token: 0x1700120A RID: 4618
		// (get) Token: 0x06005016 RID: 20502 RVA: 0x00218C7A File Offset: 0x00216E7A
		// (set) Token: 0x06005017 RID: 20503 RVA: 0x00218C8C File Offset: 0x00216E8C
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

		// Token: 0x06005018 RID: 20504 RVA: 0x00218CAF File Offset: 0x00216EAF
		public void SetValue(object Value, Style Style)
		{
			this.oO_o_00.0__o..SetValue(RuntimeHelpers.GetObjectValue(Value), Style.o.o0__O_0oO.);
		}

		// Token: 0x06005019 RID: 20505 RVA: 0x00218CC8 File Offset: 0x00216EC8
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

		// Token: 0x1700120B RID: 4619
		// (get) Token: 0x0600501A RID: 20506 RVA: 0x00218D7E File Offset: 0x00216F7E
		// (set) Token: 0x0600501B RID: 20507 RVA: 0x00218D8B File Offset: 0x00216F8B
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

		// Token: 0x04002187 RID: 8583
		private XLSheet <<EMPTY_NAME>>;

		// Token: 0x04002188 RID: 8584
		private XLCell <<EMPTY_NAME>>;

		// Token: 0x04002189 RID: 8585
		private int <<EMPTY_NAME>>;

		// Token: 0x0400218A RID: 8586
		private int <<EMPTY_NAME>>;
	}
}
