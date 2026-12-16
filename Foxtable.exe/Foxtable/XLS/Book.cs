using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.C1Excel;
using Foxtable.My;
using Microsoft.Office.Interop.Excel;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.XLS
{
	/// <summary>
	/// Excel工作簿
	/// </summary>
	// Token: 0x020004EC RID: 1260
	[o_00__("1150")]
	public class Book
	{
		// Token: 0x060052CA RID: 21194 RVA: 0x0024E904 File Offset: 0x0024CB04
		public Book()
		{
			this.Oo_.0_0O0__. = new Dictionary<string, object>();
			this.O__._O000_. = false;
			this.o_o_o_._o. = new Dictionary<string, List<DataRow>>();
			this.o.0ooOOOOoOO0. = new Book.OOoo_o000();
			this.O.0OO0Oo. = new Book.OOoo_o000();
			this.O__._O000_. = new Dictionary<string, int>();
			this.o.O_oO. = new Dictionary<string, int>();
			this.O0oo._O0. = new Dictionary<string, int>();
			this.O__._O000_. = new Dictionary<string, string>();
			this.o0O__oO0.00_. = new Dictionary<string, string>();
			this.oO.o0__. = new Dictionary<string, int>();
			this.O_.0o__O. = new Dictionary<string, int>();
			this.o.0ooOOOOoOO0. = new List<int>();
			this.O__._O000_. = new RichTextBox();
			this.o_o_o_._o. = new tempDataTableCollection();
			this.O__._O000_. = new List<O0_0_00O0o00>();
			this.O__._O000_. = new List<O__>();
			this.o0O__oO0.00_. = true;
			this.oO.o0__. = true;
			this.o_o_o_._o. = new C1XLBook();
			this.o_o_o_._o..DefaultFont = new System.Drawing.Font("宋体", 12f, FontStyle.Regular);
			if (Foxtable.My.b.ooOO_.Oo0o00OO.().Count > 61)
			{
				O00O0_oo_.O0_.O_00.(true);
			}
		}

		/// <summary>
		/// 根据现有的文件生成一个工作簿
		/// </summary>
		/// <param name="FileName">Excel文件，含路径</param>
		// Token: 0x060052CB RID: 21195 RVA: 0x0024EA18 File Offset: 0x0024CC18
		public Book(string A_0)
		{
			this.Oo_.0_0O0__. = new Dictionary<string, object>();
			this.O__._O000_. = false;
			this.o_o_o_._o. = new Dictionary<string, List<DataRow>>();
			this.o.0ooOOOOoOO0. = new Book.OOoo_o000();
			this.O.0OO0Oo. = new Book.OOoo_o000();
			this.O__._O000_. = new Dictionary<string, int>();
			this.o.O_oO. = new Dictionary<string, int>();
			this.O0oo._O0. = new Dictionary<string, int>();
			this.O__._O000_. = new Dictionary<string, string>();
			this.o0O__oO0.00_. = new Dictionary<string, string>();
			this.oO.o0__. = new Dictionary<string, int>();
			this.O_.0o__O. = new Dictionary<string, int>();
			this.o.0ooOOOOoOO0. = new List<int>();
			this.O__._O000_. = new RichTextBox();
			this.o_o_o_._o. = new tempDataTableCollection();
			this.O__._O000_. = new List<O0_0_00O0o00>();
			this.O__._O000_. = new List<O__>();
			this.o0O__oO0.00_. = true;
			this.oO.o0__. = true;
			this.o_o_o_._o. = new C1XLBook();
			this.Oo_.0_0O0__. = A_0;
			if (A_0.ToLower().EndsWith(".xlsx"))
			{
				this.o_o_o_._o..CompatibilityMode = CompatibilityMode.Excel2007;
			}
			else
			{
				this.o_o_o_._o..CompatibilityMode = CompatibilityMode.Excel2003;
			}
			this.o_o_o_._o..Load(O0_0_O__.oo_0._0.(A_0));
		}

		// Token: 0x17001202 RID: 4610
		// (get) Token: 0x060052CC RID: 21196 RVA: 0x0024EB3F File Offset: 0x0024CD3F
		public static Assembly ExtendAsm
		{
			get
			{
				if (!Book.o_OO_.o.)
				{
					Book.o_OO_.o. = true;
					Book.Oo_.0_0O0__. = Book.O__0__oO.oOoo.();
				}
				return Book.Oo_.0_0O0__.;
			}
		}

		/// <summary>
		/// 在基于模板生成Excel报表时，此属性返回模板名称，不含路径和扩展名，
		/// </summary>
		// Token: 0x17001203 RID: 4611
		// (get) Token: 0x060052CD RID: 21197 RVA: 0x0024EB5D File Offset: 0x0024CD5D
		[o_00__("1953")]
		public string TempLate
		{
			get
			{
				return Path.GetFileNameWithoutExtension(this.Oo_.0_0O0__.);
			}
		}

		/// <summary>
		/// 在基于模板生成Excel报表时，此属性返回正在生成的工作表的名称。
		/// </summary>
		// Token: 0x17001204 RID: 4612
		// (get) Token: 0x060052CE RID: 21198 RVA: 0x0024EB6A File Offset: 0x0024CD6A
		[o_00__("1953")]
		public string CurrentSheetName
		{
			get
			{
				return this.OoO.OooOoO0.;
			}
		}

		/// <summary>
		/// 返回一个集合，包括模板文件中的所有标记
		/// </summary>
		// Token: 0x17001205 RID: 4613
		// (get) Token: 0x060052CF RID: 21199 RVA: 0x0024EB72 File Offset: 0x0024CD72
		[o_00__("1954")]
		public Dictionary<string, object> Marks
		{
			get
			{
				return this.Oo_.0_0O0__.;
			}
		}

		/// <summary>
		/// 如果报表模板中设置了合并列，可以用此属性指定合并类型，默认为标准合并，如果需要自由合并，可以将此属性设为True
		/// </summary>
		// Token: 0x17001206 RID: 4614
		// (get) Token: 0x060052D0 RID: 21200 RVA: 0x0024EB7A File Offset: 0x0024CD7A
		// (set) Token: 0x060052D1 RID: 21201 RVA: 0x0024EB82 File Offset: 0x0024CD82
		public bool MergeFree
		{
			get
			{
				return this.O__._O000_.;
			}
			set
			{
				this.O__._O000_. = value;
			}
		}

		// Token: 0x17001207 RID: 4615
		// (get) Token: 0x060052D2 RID: 21202 RVA: 0x0024EB8B File Offset: 0x0024CD8B
		// (set) Token: 0x060052D3 RID: 21203 RVA: 0x0024EB93 File Offset: 0x0024CD93
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool PreBuild
		{
			get
			{
				return this.o0O__oO0.00_.;
			}
			set
			{
				this.o0O__oO0.00_. = value;
			}
		}

		/// <summary>
		/// 根据模板生成报表
		/// </summary>
		/// <param name="Indexes">可选参数，指定Build方法跳过某些表，保持原样</param>
		// Token: 0x060052D4 RID: 21204 RVA: 0x0024EB9C File Offset: 0x0024CD9C
		[o_00__("1151")]
		public bool Build(params int[] Indexes)
		{
			this.O.0OO0Oo..oO_o_00.0__o. = this.o_o_o_._o.;
			this.o.0ooOOOOoOO0..oO_o_00.0__o. = this.o_o_o_._o.;
			return this.O__0__oO.oOoo.(Indexes);
		}

		// Token: 0x060052D5 RID: 21205 RVA: 0x0024EBC8 File Offset: 0x0024CDC8
		private bool <<EMPTY_NAME>>(params int[] A_0)
		{
			List<int> list = new List<int>();
			bool flag = false;
			list.AddRange(A_0);
			if (this.O__._O000_..Count > 0)
			{
				this.O__0__oO.oOoo.();
			}
			bool result;
			try
			{
				BuildEventArgs buildEventArgs = new BuildEventArgs(this);
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "BeforeBuild", new object[]
				{
					buildEventArgs
				}, false, "Excel报表", false);
				this.o.0ooOOOOoOO0. = this.o_o_o_._o..Sheets.Count;
				int num = this.o.0ooOOOOoOO0. - 1;
				for (int i = 0; i <= num; i++)
				{
					if (!list.Contains(i))
					{
						XLSheet xlsheet = this.o_o_o_._o..Sheets[i];
						XLSheet xlsheet2 = xlsheet.Clone();
						this.OoO.OooOoO0. = xlsheet.Name;
						xlsheet2.Name = "__" + xlsheet.Name;
						xlsheet2.Rows.Clear();
						xlsheet2.MergedCells.Clear();
						this.o_o_o_._o..Sheets.Add(xlsheet2);
						xlsheet2.DefaultRowHeight = xlsheet.DefaultRowHeight;
						xlsheet2.DefaultColumnWidth = xlsheet.DefaultColumnWidth;
						if (!this.Oo_.0_0O0__.(xlsheet))
						{
							return false;
						}
						int a_ = 0;
						int a_2 = -1;
						int num2;
						int num3;
						if (this.o.O_oO..ContainsKey("FooterRow".ToLower()))
						{
							num2 = this.o.O_oO.["FooterRow".ToLower()];
							num3 = num2;
							if (this.O0oo._O0..ContainsKey("FooterRow".ToLower()))
							{
								num3 = this.O0oo._O0.["FooterRow".ToLower()];
							}
						}
						int o.0OO0Oo. = this.O.0OO0Oo.;
						for (int j = 0; j <= o.0OO0Oo.; j++)
						{
							if (num2 <= 0 || j < num2 || j > num3)
							{
								string text = xlsheet[j, 0].Text.Trim(new char[]
								{
									' ',
									'\r',
									'\n'
								});
								if (Operators.CompareString(text, "", true) > 0)
								{
									if (Operators.CompareString(text, "<HeaderRow>", true) == 0 & !flag)
									{
										flag = true;
										PageHeaderEventArgs pageHeaderEventArgs = new PageHeaderEventArgs(this);
										O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "BuildPageHeader", new object[]
										{
											pageHeaderEventArgs
										}, false, "Excel报表", false);
									}
									if (Operators.CompareString(text, "{Skip}", true) == 0)
									{
										goto IL_30F;
									}
									if (LikeOperator.LikeString(text, "<*>", CompareMethod.Text) && text.Length >= 3 && Operators.CompareString(text, "<HeaderRow>", true) != 0 && Operators.CompareString(text, "<FooterRow>", true) != 0)
									{
										text = text.Substring(1, text.Length - 2);
										text = text.Split(new char[]
										{
											','
										})[0];
										if (this.o.O_oO..ContainsKey(text))
										{
											this.O__0__oO.oOoo.(xlsheet, xlsheet2, a_, a_2);
											this.O__0__oO.oOoo.(text, null, xlsheet, xlsheet2, 0, null);
											if (this.O0oo._O0..ContainsKey(text))
											{
												j = this.O0oo._O0.[text];
											}
											a_ = j + 1;
											goto IL_30F;
										}
									}
								}
								this.O__0__oO.oOoo.(xlsheet, j, xlsheet2, xlsheet2.Rows.Count, null, 0, null, null);
								a_2 = j;
							}
							IL_30F:;
						}
						this.O__0__oO.oOoo.(xlsheet, xlsheet2, a_, a_2);
						if (this.o.0ooOOOOoOO0..Count > 0)
						{
							int[] array = new int[this.o.0ooOOOOoOO0..Count - 1 + 1];
							int[] array2 = new int[this.o.0ooOOOOoOO0..Count - 1 + 1];
							string[] array3 = new string[this.o.0ooOOOOoOO0..Count - 1 + 1];
							string[] array4 = new string[this.o.0ooOOOOoOO0..Count - 1 + 1];
							int num4 = this.o.0ooOOOOoOO0..Count - 1;
							for (int k = 0; k <= num4; k++)
							{
								int num5 = this.o.0ooOOOOoOO0.[k];
								array3[k] = xlsheet2[0, num5].Text;
							}
							int num6 = xlsheet2.Rows.Count - 1;
							for (int l = 1; l <= num6; l++)
							{
								int num7 = this.o.0ooOOOOoOO0..Count - 1;
								for (int m = 0; m <= num7; m++)
								{
									int num5 = this.o.0ooOOOOoOO0.[m];
									if (xlsheet2[l, num5].Value == DBNull.Value)
									{
										array4[m] = "";
									}
									else
									{
										array4[m] = xlsheet2[l, num5].Text;
									}
									if (Operators.CompareString(array4[m], "", true) > 0 && Operators.CompareString(array3[m], "", true) > 0 && Operators.CompareString(array4[m], array3[m], true) == 0)
									{
										array2[m] = l;
									}
									else
									{
										if (array2[m] > array[m])
										{
											xlsheet2.MergedCells.Add(array[m], num5 - 1, array2[m] - array[m] + 1, this.Oo_.0_0O0__.(xlsheet2, array[m], num5 - 1));
										}
										array[m] = l;
										array2[m] = l;
										array3[m] = array4[m];
										if (!this.MergeFree)
										{
											int num8 = m + 1;
											int num9 = this.o.0ooOOOOoOO0..Count - 1;
											for (int n = num8; n <= num9; n++)
											{
												if (array2[n] > array[n])
												{
													xlsheet2.MergedCells.Add(array[n], this.o.0ooOOOOoOO0.[n] - 1, array2[n] - array[n] + 1, this.Oo_.0_0O0__.(xlsheet2, array[n], this.o.0ooOOOOoOO0.[n] - 1));
												}
												array[n] = l;
												array2[n] = l;
												if (xlsheet2[l, this.o.0ooOOOOoOO0.[n]].Value == DBNull.Value)
												{
													array3[n] = "";
												}
												else
												{
													array3[n] = xlsheet2[l, this.o.0ooOOOOoOO0.[n]].Text;
												}
												array4[n] = array3[n];
											}
										}
									}
									if (array2[m] > array[m] && l == xlsheet2.Rows.Count - 1)
									{
										xlsheet2.MergedCells.Add(array[m], num5 - 1, array2[m] - array[m] + 1, this.Oo_.0_0O0__.(xlsheet2, array[m], num5 - 1));
									}
								}
							}
						}
					}
				}
				for (int num10 = this.o.0ooOOOOoOO0. - 1; num10 >= 0; num10 += -1)
				{
					if (!list.Contains(num10))
					{
						this.o_o_o_._o..Sheets.RemoveAt(num10);
					}
				}
				try
				{
					foreach (object obj in ((IEnumerable)this.o_o_o_._o..Sheets))
					{
						XLSheet xlsheet3 = (XLSheet)obj;
						if (xlsheet3.Name.StartsWith("__"))
						{
							xlsheet3.Name = xlsheet3.Name.TrimStart(new char[]
							{
								'_'
							});
							if (xlsheet3.Columns.Count > 0)
							{
								List<XLCellRange> list2 = new List<XLCellRange>();
								try
								{
									foreach (object obj2 in ((IEnumerable)xlsheet3.MergedCells))
									{
										XLCellRange item = (XLCellRange)obj2;
										list2.Add(item);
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
								xlsheet3.Columns.RemoveAt(0);
								try
								{
									foreach (XLCellRange cr in list2)
									{
										xlsheet3.MergedCells.Add(cr);
									}
								}
								finally
								{
									List<XLCellRange>.Enumerator enumerator3;
									((IDisposable)enumerator3).Dispose();
								}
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
				if (O00O0_oo_.O.0_oO_0O0_.())
				{
					try
					{
						foreach (object obj3 in ((IEnumerable)this.o_o_o_._o..Sheets))
						{
							((XLSheet)obj3).PrintSettings.Header = "www.foxtable.com";
						}
					}
					finally
					{
						IEnumerator enumerator4;
						if (enumerator4 is IDisposable)
						{
							(enumerator4 as IDisposable).Dispose();
						}
					}
				}
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "AfterBuild", new object[]
				{
					buildEventArgs
				}, false, "Excel报表", false);
				result = true;
			}
			catch (Exception a_3)
			{
				O0_0_O__.o0OOo__._o.(a_3, "");
				result = false;
			}
			return result;
		}

		// Token: 0x060052D6 RID: 21206 RVA: 0x0024F4A0 File Offset: 0x0024D6A0
		private int <<EMPTY_NAME>>(XLSheet A_0, int A_1, int A_2)
		{
			try
			{
				foreach (object obj in ((IEnumerable)A_0.MergedCells))
				{
					XLCellRange xlcellRange = (XLCellRange)obj;
					if (xlcellRange.ColumnFrom == A_2 && xlcellRange.RowFrom == A_1)
					{
						return xlcellRange.ColumnCount;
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
			return 1;
		}

		// Token: 0x060052D7 RID: 21207 RVA: 0x0024F514 File Offset: 0x0024D714
		private void <<EMPTY_NAME>>(XLSheet A_0, XLSheet A_1, int A_2, int A_3)
		{
			object[] a_ = new object[]
			{
				A_0,
				A_1,
				A_2,
				A_3,
				O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()]
			};
			O00O0_oo_.OOoo0_00.O0o_O.(Book.ExtendAsm, "CopyMergeCells", a_, false, "", false);
		}

		// Token: 0x060052D8 RID: 21208 RVA: 0x0024F574 File Offset: 0x0024D774
		private void <<EMPTY_NAME>>(string A_0, DataRow A_1, XLSheet A_2, XLSheet A_3, int A_4, List<DataRow> A_5)
		{
			int num;
			int num51;
			object obj2;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				int num3 = this.o.O_oO.[A_0];
				IL_17:
				num2 = 3;
				int num4 = num3;
				IL_1D:
				num2 = 4;
				List<DataRow> list = new List<DataRow>();
				IL_26:
				num2 = 5;
				List<DataRow> list2 = new List<DataRow>();
				IL_2F:
				num2 = 6;
				int a_ = num3;
				IL_35:
				num2 = 7;
				int a_2 = -1;
				IL_3A:
				num2 = 8;
				int num5 = 1;
				IL_3F:
				num2 = 9;
				if (!this.O0oo._O0..ContainsKey(A_0))
				{
					goto IL_61;
				}
				IL_50:
				num2 = 10;
				num4 = this.O0oo._O0.[A_0];
				IL_61:
				num2 = 11;
				if (!this.oO.o0__..ContainsKey(A_0))
				{
					goto IL_83;
				}
				IL_72:
				num2 = 12;
				int num6 = this.oO.o0__.[A_0];
				IL_83:
				num2 = 13;
				if (!this.o.O_oO..ContainsKey("FooterRow".ToLower()))
				{
					goto IL_F2;
				}
				IL_9D:
				num2 = 14;
				int num7 = this.o.O_oO.["FooterRow".ToLower()];
				IL_B7:
				num2 = 15;
				int num8 = num7;
				IL_BE:
				num2 = 16;
				if (!this.O0oo._O0..ContainsKey("FooterRow".ToLower()))
				{
					goto IL_F2;
				}
				IL_D8:
				num2 = 17;
				num8 = this.O0oo._O0.["FooterRow".ToLower()];
				IL_F2:
				num2 = 18;
				if (A_1 == null || A_1.Table.DataSet == null)
				{
					goto IL_275;
				}
				IL_10B:
				num2 = 19;
				IEnumerator enumerator = A_1.Table.DataSet.Relations.GetEnumerator();
				bool flag;
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					DataRelation dataRelation = (DataRelation)obj;
					IL_138:
					num2 = 20;
					if (Operators.CompareString(dataRelation.ParentTable.TableName, A_1.Table.TableName, true) == 0 && Operators.CompareString(dataRelation.ChildTable.TableName, this.o_o_o_._o.[A_0].Name, true) == 0)
					{
						IL_185:
						num2 = 21;
						string sort = "";
						IL_18F:
						num2 = 22;
						string filterExpression = "";
						IL_199:
						num2 = 23;
						if (this.o0O__oO0.00_..ContainsKey(A_0))
						{
							IL_1AA:
							num2 = 24;
							sort = this.o0O__oO0.00_.[A_0];
						}
						IL_1BB:
						num2 = 25;
						if (this.O__._O000_..ContainsKey(A_0))
						{
							IL_1CC:
							num2 = 26;
							filterExpression = OooOOoOOo.oOooo_.OO_0o0.(A_1, this.o_o_o_._o.[A_0].Name) + " And " + this.O__._O000_.[A_0];
						}
						else
						{
							IL_200:
							num2 = 28;
							filterExpression = OooOOoOOo.oOooo_.OO_0o0.(A_1, this.o_o_o_._o.[A_0].Name);
						}
						IL_21C:
						num2 = 29;
						DataRow[] collection = this.o_o_o_._o.[A_0].BaseTable.Select(filterExpression, sort);
						IL_23B:
						num2 = 30;
						list.AddRange(collection);
						IL_247:
						num2 = 31;
						flag = true;
						break;
					}
					IL_24E:
					num2 = 33;
				}
				IL_25D:
				num2 = 34;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
				IL_275:
				num2 = 35;
				if (flag)
				{
					goto IL_630;
				}
				IL_27E:
				num2 = 36;
				string text = "";
				IL_288:
				num2 = 37;
				if (!this.O__._O000_..ContainsKey(A_0))
				{
					goto IL_2AA;
				}
				IL_299:
				num2 = 38;
				text = this.O__._O000_.[A_0];
				IL_2AA:
				num2 = 39;
				string text2 = "";
				IL_2B4:
				num2 = 40;
				if (!this.o0O__oO0.00_..ContainsKey(A_0))
				{
					goto IL_2D6;
				}
				IL_2C5:
				num2 = 41;
				text2 = this.o0O__oO0.00_.[A_0];
				IL_2D6:
				num2 = 42;
				if (this.o_o_o_._o.[A_0].BaseTable.DataSet != this.o_o_o_._o.)
				{
					goto IL_33C;
				}
				IL_2F7:
				num2 = 43;
				if (Operators.CompareString(text, "all", true) != 0)
				{
					goto IL_313;
				}
				IL_309:
				num2 = 44;
				text = "";
				IL_313:
				num2 = 45;
				list.AddRange(this.o_o_o_._o.[A_0].BaseTable.Select(text, text2));
				goto IL_613;
				IL_33C:
				num2 = 47;
				if (Operators.CompareString(OO_00oOO.CurrentTable.DataTable.Name, A_0, true) != 0)
				{
					goto IL_363;
				}
				IL_357:
				num2 = 48;
				Table table = OO_00oOO.CurrentTable;
				goto IL_373;
				IL_363:
				num2 = 50;
				table = OO_00oOO.Tables[A_0];
				IL_373:
				num2 = 51;
				if (this.O__._O000_..ContainsKey(A_0))
				{
					goto IL_562;
				}
				IL_387:
				num2 = 52;
				int topRow = table.foxGrid.Selection.TopRow;
				int bottomRow = table.foxGrid.Selection.BottomRow;
				for (int i = topRow; i <= bottomRow; i++)
				{
					IL_3BA:
					num2 = 53;
					if (i < table.foxGrid.Rows.Fixed)
					{
						break;
					}
					IL_3D2:
					num2 = 55;
					if (table.foxGrid.Rows[i].DataIndex >= 0)
					{
						IL_3F0:
						num2 = 56;
						list.Add(table.View.O_.o_oOo_O.(table.foxGrid.Rows[i].DataIndex).Row);
					}
					IL_423:
					num2 = 57;
				}
				IL_432:
				num2 = 58;
				if (Operators.CompareString(text2, "", true) <= 0 || list.Count <= 0)
				{
					goto IL_613;
				}
				IL_455:
				num2 = 59;
				System.Data.DataTable dataTable = this.O__0__oO.oOoo.(list[0].Table);
				IL_46D:
				num2 = 60;
				dataTable.Columns.Add("Column!@#()_ForRow", typeof(DataRow));
				IL_48C:
				num2 = 61;
				List<DataRow>.Enumerator enumerator2 = list.GetEnumerator();
				while (enumerator2.MoveNext())
				{
					DataRow dataRow = enumerator2.Current;
					IL_4A3:
					num2 = 62;
					dataTable.ImportRow(dataRow);
					IL_4AF:
					num2 = 63;
					dataTable.Rows[dataTable.Rows.Count - 1]["Column!@#()_ForRow"] = dataRow;
					IL_4D8:
					num2 = 64;
				}
				IL_4E4:
				num2 = 65;
				((IDisposable)enumerator2).Dispose();
				IL_4F4:
				num2 = 66;
				list.Clear();
				IL_4FE:
				num2 = 67;
				foreach (DataRow dataRow2 in dataTable.Select("", text2))
				{
					IL_51D:
					num2 = 68;
					list.Add((DataRow)dataRow2["Column!@#()_ForRow"]);
					IL_538:
					num2 = 69;
				}
				IL_549:
				num2 = 70;
				dataTable.Reset();
				IL_553:
				num2 = 71;
				dataTable.Dispose();
				goto IL_613;
				IL_562:
				num2 = 73;
				if (Operators.CompareString(text2, "", true) != 0)
				{
					goto IL_585;
				}
				IL_574:
				num2 = 74;
				text2 = table.View.o_O0_O._OOO.();
				IL_585:
				num2 = 75;
				if (Operators.CompareString(text, "ALL", true) != 0)
				{
					goto IL_5AA;
				}
				IL_597:
				num2 = 76;
				text = table.View.oOOo0.oO0oO0.();
				goto IL_5E4;
				IL_5AA:
				num2 = 78;
				if (Operators.CompareString(table.View.oOOo0.oO0oO0.(), "", true) <= 0)
				{
					goto IL_5E4;
				}
				IL_5C7:
				num2 = 79;
				text = text + " And " + table.View.oOOo0.oO0oO0.();
				IL_5E4:
				num2 = 80;
				DataRow[] collection2 = OO_00oOO.Tables[A_0].DataTable.BaseTable.Select(text, text2);
				IL_607:
				num2 = 81;
				list.AddRange(collection2);
				IL_613:
				num2 = 82;
				if (Operators.CompareString(A_0, this.OOOOO0O.__OOOO., true) != 0)
				{
					goto IL_630;
				}
				IL_625:
				num2 = 83;
				this.O__._O000_. = list;
				IL_630:
				num2 = 84;
				if (num6 >= 0)
				{
					goto IL_64B;
				}
				IL_638:
				num2 = 85;
				num6 = Math.Abs(num6);
				IL_644:
				num2 = 86;
				int num9 = num6;
				IL_64B:
				num2 = 87;
				int count = list.Count;
				IL_657:
				num2 = 88;
				if (!this.O_.0o__O..ContainsKey(A_0))
				{
					goto IL_67F;
				}
				IL_668:
				num2 = 89;
				num5 = Math.Max(1, this.O_.0o__O.[A_0]);
				IL_67F:
				num2 = 90;
				if (count != 0 || num9 <= 0)
				{
					goto IL_75E;
				}
				IL_691:
				num2 = 91;
				int num10 = num9 - 1;
				for (int k = 0; k <= num10; k++)
				{
					IL_6A2:
					num2 = 92;
					DetailEventArgs detailEventArgs = new DetailEventArgs(this, A_0, null);
					IL_6AF:
					num2 = 93;
					O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "BuildDetail", new object[]
					{
						detailEventArgs
					}, false, "Excel报表", false);
					IL_6D4:
					num2 = 94;
					a_ = num3;
					IL_6DB:
					num2 = 95;
					int num11 = num3;
					int num12 = num4;
					int l = num11;
					while (l <= num12)
					{
						IL_6E8:
						num2 = 96;
						if (num7 <= 0)
						{
							goto IL_6FF;
						}
						IL_6F0:
						num2 = 97;
						if (l < num7 || l > num8)
						{
							goto IL_6FF;
						}
						IL_726:
						num2 = 101;
						l++;
						continue;
						IL_6FF:
						num2 = 99;
						this.O__0__oO.oOoo.(A_2, l, A_3, A_3.Rows.Count, null, k, null, list);
						IL_71F:
						num2 = 100;
						a_2 = l;
						goto IL_726;
					}
					IL_735:
					num2 = 102;
					this.O__0__oO.oOoo.(A_2, A_3, a_, a_2);
					IL_745:
					num2 = 103;
				}
				IL_757:
				num2 = 104;
				int num13 = num9;
				IL_75E:
				num2 = 105;
				int num14 = count - 1;
				int num15 = num5;
				int num16 = 0;
				while ((num15 >> 31 ^ num16) <= (num15 >> 31 ^ num14))
				{
					IL_773:
					num2 = 106;
					DataRow dataRow3;
					if (num16 < list.Count)
					{
						IL_781:
						num2 = 107;
						dataRow3 = list[num16];
						IL_78F:
						num2 = 108;
						list2.Add(dataRow3);
					}
					else
					{
						IL_79D:
						num2 = 110;
						dataRow3 = null;
					}
					IL_7A3:
					num2 = 111;
					if (dataRow3 != null)
					{
						IL_7AD:
						num2 = 112;
						this.o.0ooOOOOoOO0..oo_O.OoO0OOoo_.(num16, num5, list);
						IL_7C1:
						num2 = 113;
						List<Book.oo0OO0_0o0O_O>.Enumerator enumerator3 = this.o.0ooOOOOoOO0..oO_o_00.0__o..GetEnumerator();
						while (enumerator3.MoveNext())
						{
							Book.oo0OO0_0o0O_O oo0OO0_0o0O_O = enumerator3.Current;
							IL_7E4:
							num2 = 114;
							GroupHeaderEventArgs groupHeaderEventArgs = new GroupHeaderEventArgs(this, oo0OO0_0o0O_O.oo_O.OoO0OOoo_., oo0OO0_0o0O_O.o.O_oO., new DataRow(dataRow3), false);
							IL_805:
							num2 = 115;
							O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "BuildGroupHeader", new object[]
							{
								groupHeaderEventArgs
							}, false, "Excel报表", false);
							IL_82A:
							num2 = 116;
							int num17 = oo0OO0_0o0O_O.o_o_o_._o.;
							int oo_OO.Oo_0O__0. = oo0OO0_0o0O_O.oo_OO.Oo_0O__0.;
							for (int m = num17; m <= oo_OO.Oo_0O__0.; m++)
							{
								IL_841:
								num2 = 117;
								this.O__0__oO.oOoo.(A_2, m, A_3, A_3.Rows.Count, dataRow3, 0, null, null);
								IL_860:
								num2 = 118;
							}
							IL_86F:
							num2 = 119;
							this.O__0__oO.oOoo.(A_2, A_3, oo0OO0_0o0O_O.o_o_o_._o., oo0OO0_0o0O_O.oo_OO.Oo_0O__0.);
							IL_889:
							num2 = 120;
						}
						IL_898:
						num2 = 121;
						((IDisposable)enumerator3).Dispose();
						IL_8A8:
						num2 = 122;
						this.o.0ooOOOOoOO0..oO_o_00.0__o..Clear();
					}
					IL_8BB:
					num2 = 123;
					DetailEventArgs detailEventArgs2 = new DetailEventArgs(this, A_0, new DataRow(dataRow3));
					IL_8CE:
					num2 = 124;
					if (dataRow3 != null)
					{
						IL_8D5:
						num2 = 125;
						detailEventArgs2 = new DetailEventArgs(this, A_0, new DataRow(dataRow3));
					}
					else
					{
						IL_8EA:
						num2 = 127;
						detailEventArgs2 = new DetailEventArgs(this, A_0, null);
					}
					IL_8F7:
					num2 = 128;
					O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "BuildDetail", new object[]
					{
						detailEventArgs2
					}, false, "Excel报表", false);
					IL_91F:
					num2 = 129;
					a_ = num3;
					IL_929:
					num2 = 130;
					int num18 = num3;
					int num19 = num4;
					int n = num18;
					while (n <= num19)
					{
						IL_93C:
						num2 = 131;
						if (num7 <= 0)
						{
							goto IL_95C;
						}
						IL_947:
						num2 = 132;
						if (n < num7 || n > num8)
						{
							goto IL_95C;
						}
						IL_AFC:
						num2 = 150;
						n++;
						continue;
						IL_95C:
						num2 = 134;
						string text3 = A_2[n, 0].Text.Trim(new char[]
						{
							' ',
							'\n',
							'\r'
						});
						IL_988:
						num2 = 135;
						if (n > num3 && n < num4 && dataRow3 != null && Operators.CompareString(text3, "", true) > 0)
						{
							IL_9BA:
							num2 = 136;
							if (LikeOperator.LikeString(text3, "<*>", CompareMethod.Text) && text3.Length >= 3 && Operators.CompareString(text3, "<HeaderRow>", true) != 0 && Operators.CompareString(text3, "<FooterRow>", true) != 0)
							{
								IL_A03:
								num2 = 137;
								text3 = text3.Substring(1, text3.Length - 2);
								IL_A1C:
								num2 = 138;
								string[] array2 = text3.Split(new char[]
								{
									','
								});
								IL_A36:
								num2 = 139;
								text3 = array2[0];
								IL_A42:
								num2 = 140;
								if (this.o.O_oO..ContainsKey(text3))
								{
									IL_A57:
									num2 = 141;
									this.O__0__oO.oOoo.(A_2, A_3, a_, a_2);
									IL_A6A:
									num2 = 142;
									this.O__0__oO.oOoo.(text3, dataRow3, A_2, A_3, num16, list);
									IL_A81:
									num2 = 143;
									if (this.O0oo._O0..ContainsKey(text3))
									{
										IL_A96:
										num2 = 144;
										n = this.O0oo._O0.[text3];
									}
									IL_AAB:
									num2 = 145;
									a_ = n + 1;
									goto IL_AFC;
								}
							}
						}
						IL_AB9:
						num2 = 147;
						if (Operators.CompareString(text3, "{Skip}", true) != 0)
						{
							IL_ACE:
							num2 = 148;
							this.O__0__oO.oOoo.(A_2, n, A_3, A_3.Rows.Count, dataRow3, num16, null, list);
						}
						IL_AF2:
						num2 = 149;
						a_2 = n;
						goto IL_AFC;
					}
					IL_B11:
					num2 = 151;
					this.O__0__oO.oOoo.(A_2, A_3, a_, a_2);
					IL_B24:
					num2 = 152;
					num13++;
					IL_B30:
					num2 = 153;
					if (dataRow3 != null)
					{
						IL_B3D:
						num2 = 154;
						if (dataRow3 != null)
						{
							IL_B4A:
							num2 = 155;
							this.O.0OO0Oo..oo_OO.Oo_0O__0.(num16, num5, list);
							IL_B61:
							num2 = 156;
							if (this.O.0OO0Oo..oO_o_00.0__o.)
							{
								IL_B77:
								num2 = 157;
								if (num13 < num9)
								{
									IL_B86:
									num2 = 158;
									int num20 = num13 + 1;
									int num21 = num9;
									for (int num22 = num20; num22 <= num21; num22++)
									{
										IL_B9B:
										num2 = 159;
										detailEventArgs2 = new DetailEventArgs(this, A_0, null);
										IL_BAB:
										num2 = 160;
										O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "BuildDetail", new object[]
										{
											detailEventArgs2
										}, false, "Excel报表", false);
										IL_BD3:
										num2 = 161;
										a_ = num3;
										IL_BDD:
										num2 = 162;
										int num23 = num3;
										int num24 = num4;
										int num25 = num23;
										while (num25 <= num24)
										{
											IL_BED:
											num2 = 163;
											if (num7 <= 0)
											{
												goto IL_C0A;
											}
											IL_BF8:
											num2 = 164;
											if (num25 < num7 || num25 > num8)
											{
												goto IL_C0A;
											}
											IL_C37:
											num2 = 168;
											num25++;
											continue;
											IL_C0A:
											num2 = 166;
											this.O__0__oO.oOoo.(A_2, num25, A_3, A_3.Rows.Count, null, num16, null, list);
											IL_C2D:
											num2 = 167;
											a_2 = num25;
											goto IL_C37;
										}
										IL_C49:
										num2 = 169;
										this.O__0__oO.oOoo.(A_2, A_3, a_, a_2);
										IL_C5C:
										num2 = 170;
									}
									IL_C71:
									num2 = 171;
									num13 = num9;
								}
							}
							IL_C7B:
							num2 = 172;
							int num26 = this.O.0OO0Oo..oo.OOo..Count - 1;
							for (int num27 = 0; num27 <= num26; num27++)
							{
								IL_C9D:
								num2 = 173;
								Book.oo0OO0_0o0O_O oo0OO0_0o0O_O2 = this.O.0OO0Oo..oo.OOo.[num27];
								IL_CB7:
								num2 = 174;
								GroupFooterEventArgs groupFooterEventArgs = new GroupFooterEventArgs(this, oo0OO0_0o0O_O2.oo_O.OoO0OOoo_., oo0OO0_0o0O_O2.o.O_oO., oo0OO0_0o0O_O2.o_o_o_._o., this.o_o_o_._o.[this.o_o_o_._o.[oo0OO0_0o0O_O2.oo_O.OoO0OOoo_.].Name]);
								IL_CFC:
								num2 = 175;
								O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "BuildGroupFooter", new object[]
								{
									groupFooterEventArgs
								}, false, "Excel报表", false);
								IL_D24:
								num2 = 176;
								int num28 = oo0OO0_0o0O_O2.o_o_o_._o.;
								int oo_OO.Oo_0O__0.2 = oo0OO0_0o0O_O2.oo_OO.Oo_0O__0.;
								for (int num29 = num28; num29 <= oo_OO.Oo_0O__0.2; num29++)
								{
									IL_D3E:
									num2 = 177;
									this.O__0__oO.oOoo.(A_2, num29, A_3, A_3.Rows.Count, dataRow3, 0, oo0OO0_0o0O_O2.o_o_o_._o., null);
									IL_D66:
									num2 = 178;
								}
								IL_D78:
								num2 = 179;
								this.O__0__oO.oOoo.(A_2, A_3, oo0OO0_0o0O_O2.o_o_o_._o., oo0OO0_0o0O_O2.oo_OO.Oo_0O__0.);
								IL_D95:
								num2 = 180;
							}
							IL_DAA:
							num2 = 181;
							this.O.0OO0Oo..oo_O.OoO0OOoo_.();
						}
					}
					IL_DBB:
					num2 = 182;
					if (num16 == count - 1 || num16 + num5 >= count)
					{
						IL_DD5:
						num2 = 183;
						if (num13 < num9)
						{
							IL_DE4:
							num2 = 184;
							int num30 = num13 + 1;
							int num31 = num9;
							for (int num32 = num30; num32 <= num31; num32++)
							{
								IL_DF9:
								num2 = 185;
								detailEventArgs2 = new DetailEventArgs(this, A_0, null);
								IL_E09:
								num2 = 186;
								O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "BuildDetail", new object[]
								{
									detailEventArgs2
								}, false, "Excel报表", false);
								IL_E31:
								num2 = 187;
								a_ = num3;
								IL_E3B:
								num2 = 188;
								int num33 = num3;
								int num34 = num4;
								int num35 = num33;
								while (num35 <= num34)
								{
									IL_E4B:
									num2 = 189;
									if (num7 <= 0)
									{
										goto IL_E68;
									}
									IL_E56:
									num2 = 190;
									if (num35 < num7 || num35 > num8)
									{
										goto IL_E68;
									}
									IL_E95:
									num2 = 194;
									num35++;
									continue;
									IL_E68:
									num2 = 192;
									this.O__0__oO.oOoo.(A_2, num35, A_3, A_3.Rows.Count, null, num16, null, list);
									IL_E8B:
									num2 = 193;
									a_2 = num35;
									goto IL_E95;
								}
								IL_EA7:
								num2 = 195;
								this.O__0__oO.oOoo.(A_2, A_3, a_, a_2);
								IL_EBA:
								num2 = 196;
							}
							IL_ECF:
							num2 = 197;
							num13 = num9;
						}
					}
					IL_ED9:
					num2 = 198;
					if (num13 == num6 || num16 + num5 >= count || this.O.0OO0Oo..oO_o_00.0__o.)
					{
						IL_EFE:
						num2 = 199;
						num13 = 0;
						IL_F07:
						num2 = 200;
						if (this.o.O_oO..ContainsKey("FooterRow".ToLower()))
						{
							IL_F27:
							num2 = 201;
							if (num7 > num4)
							{
								IL_F36:
								num2 = 202;
								PageFooterEventArgs pageFooterEventArgs = new PageFooterEventArgs(this, list2, this.o_o_o_._o.[list[0].Table.TableName]);
								IL_F63:
								num2 = 203;
								O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "BuildPageFooter", new object[]
								{
									pageFooterEventArgs
								}, false, "Excel报表", false);
								IL_F8B:
								num2 = 204;
								int num36 = num7;
								int num37 = num8;
								for (int num38 = num36; num38 <= num37; num38++)
								{
									IL_F9B:
									num2 = 205;
									this.O__0__oO.oOoo.(A_2, num38, A_3, A_3.Rows.Count, A_1, A_4, list2, A_5);
									IL_FBF:
									num2 = 206;
								}
								IL_FD1:
								num2 = 207;
								this.O__0__oO.oOoo.(A_2, A_3, num7, num8);
							}
						}
						IL_FE4:
						num2 = 208;
						list2.Clear();
						IL_FF1:
						num2 = 209;
						if (num16 + num5 < count && dataRow3 != null)
						{
							IL_100A:
							num2 = 210;
							if (!this.O__._O000_..ContainsKey(A_0))
							{
								IL_101E:
								num2 = 211;
								A_3.Rows[A_3.Rows.Count - 1].PageBreak = true;
							}
							else
							{
								IL_1046:
								num2 = 213;
								int num39;
								num39++;
								IL_1052:
								num2 = 214;
								if (num39 == this.O__._O000_.[A_0])
								{
									IL_1068:
									num2 = 215;
									num39 = 0;
									IL_1071:
									num2 = 216;
									A_3.Rows[A_3.Rows.Count - 1].PageBreak = true;
								}
							}
							IL_1097:
							num2 = 217;
							if (this.o.O_oO..ContainsKey("HeaderRow".ToLower()))
							{
								IL_10B7:
								num2 = 218;
								int num40 = this.o.O_oO.["HeaderRow".ToLower()];
								IL_10D4:
								num2 = 219;
								int num41 = num40;
								IL_10DE:
								num2 = 220;
								if (this.O0oo._O0..ContainsKey("HeaderRow".ToLower()))
								{
									IL_10FB:
									num2 = 221;
									num41 = this.O0oo._O0.["HeaderRow".ToLower()];
								}
								IL_1118:
								num2 = 222;
								if (num41 < num3)
								{
									IL_1127:
									num2 = 223;
									PageHeaderEventArgs pageHeaderEventArgs = new PageHeaderEventArgs(this);
									IL_1135:
									num2 = 224;
									O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "BuildPageHeader", new object[]
									{
										pageHeaderEventArgs
									}, false, "Excel报表", false);
									IL_115D:
									num2 = 225;
									int num42 = num40;
									int num43 = num41;
									for (int num44 = num42; num44 <= num43; num44++)
									{
										IL_116D:
										num2 = 226;
										this.O__0__oO.oOoo.(A_2, num44, A_3, A_3.Rows.Count, A_1, A_4, null, A_5);
										IL_1190:
										num2 = 227;
									}
									IL_11A2:
									num2 = 228;
									this.O__0__oO.oOoo.(A_2, A_3, num40, num41);
								}
							}
							IL_11B5:
							num2 = 229;
							this.o.0ooOOOOoOO0..o.O0o_o__0oO0.(num16, num5, list);
							IL_11CC:
							num2 = 230;
							List<Book.oo0OO0_0o0O_O>.Enumerator enumerator4 = this.o.0ooOOOOoOO0..Ooo0._..GetEnumerator();
							while (enumerator4.MoveNext())
							{
								Book.oo0OO0_0o0O_O oo0OO0_0o0O_O3 = enumerator4.Current;
								IL_11F2:
								num2 = 231;
								GroupHeaderEventArgs groupHeaderEventArgs2 = new GroupHeaderEventArgs(this, oo0OO0_0o0O_O3.oo_O.OoO0OOoo_., oo0OO0_0o0O_O3.o.O_oO., new DataRow(dataRow3), true);
								IL_1216:
								num2 = 232;
								O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "BuildGroupHeader", new object[]
								{
									groupHeaderEventArgs2
								}, false, "Excel报表", false);
								IL_123E:
								num2 = 233;
								int num45 = oo0OO0_0o0O_O3.o_o_o_._o.;
								int oo_OO.Oo_0O__0.3 = oo0OO0_0o0O_O3.oo_OO.Oo_0O__0.;
								for (int num46 = num45; num46 <= oo_OO.Oo_0O__0.3; num46++)
								{
									IL_1258:
									num2 = 234;
									this.O__0__oO.oOoo.(A_2, num46, A_3, A_3.Rows.Count, dataRow3, 0, null, null);
									IL_127A:
									num2 = 235;
								}
								IL_128C:
								num2 = 236;
								this.O__0__oO.oOoo.(A_2, A_3, oo0OO0_0o0O_O3.o_o_o_._o., oo0OO0_0o0O_O3.oo_OO.Oo_0O__0.);
								IL_12A9:
								num2 = 237;
							}
							IL_12BB:
							num2 = 238;
							((IDisposable)enumerator4).Dispose();
							IL_12CE:
							num2 = 239;
							this.o.0ooOOOOoOO0..Ooo0._..Clear();
						}
					}
					IL_12E4:
					num2 = 240;
					if (num5 > 1)
					{
						IL_12EF:
						num2 = 241;
						int num47 = num16 + 1;
						int num48 = num16 + num5 - 1;
						for (int num49 = num47; num49 <= num48; num49++)
						{
							IL_1306:
							num2 = 242;
							if (num49 > list.Count - 1)
							{
								break;
							}
							IL_1319:
							num2 = 244;
							if (!this.o.0ooOOOOoOO0..oO_o_00.0__o.(list[num16], list[num49]))
							{
								IL_133E:
								num2 = 245;
								num16 = num49 - num5;
								break;
							}
							IL_134D:
							num2 = 247;
						}
					}
					IL_135F:
					num2 = 248;
					num16 += num15;
				}
				IL_1381:
				goto IL_17B7;
				IL_1386:
				int num50 = num51 + 1;
				num51 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num50);
				IL_1778:
				goto IL_17AC;
				IL_177A:
				num51 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_178A:;
			}
			catch when (endfilter(obj2 is Exception & num != 0 & num51 == 0))
			{
				Exception ex = (Exception)obj3;
				goto IL_177A;
			}
			IL_17AC:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_17B7:
			if (num51 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x060052D9 RID: 21209 RVA: 0x00250D5C File Offset: 0x0024EF5C
		private void <<EMPTY_NAME>>(XLSheet A_0, int A_1, XLSheet A_2, int A_3, DataRow A_4, int A_5, List<DataRow> A_6, List<DataRow> A_7)
		{
			int num;
			int num8;
			object obj2;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				XLRow xlrow = A_0.Rows[A_1];
				IL_16:
				num2 = 3;
				XLRow xlrow2 = A_2.Rows[A_3];
				IL_27:
				num2 = 4;
				xlrow2.PageBreak = xlrow.PageBreak;
				IL_36:
				num2 = 5;
				if (xlrow.Height <= 0)
				{
					goto IL_52;
				}
				IL_41:
				num2 = 6;
				xlrow2.Height = xlrow.Height;
				goto IL_61;
				IL_52:
				num2 = 8;
				xlrow2.Height = A_0.DefaultRowHeight;
				IL_61:
				num2 = 9;
				xlrow2.Style = xlrow.Style;
				IL_71:
				num2 = 10;
				xlrow2.Visible = xlrow.Visible;
				IL_81:
				num2 = 11;
				if (A_4 == null)
				{
					goto IL_111;
				}
				IL_8B:
				num2 = 12;
				if (this.o_o_o_._o..ContainsKey(A_4.Table.TableName))
				{
					goto IL_CD;
				}
				IL_A7:
				num2 = 13;
				List<DataRow> value = new List<DataRow>();
				IL_B1:
				num2 = 14;
				this.o_o_o_._o..Add(A_4.Table.TableName, value);
				IL_CD:
				num2 = 15;
				if (this.o_o_o_._o.[A_4.Table.TableName].Contains(A_4))
				{
					goto IL_111;
				}
				IL_F0:
				num2 = 16;
				this.o_o_o_._o.[A_4.Table.TableName].Add(A_4);
				IL_111:
				num2 = 17;
				int ooooo0O.__OOOO. = this.OOOOO0O.__OOOO.;
				for (int i = 1; i <= ooooo0O.__OOOO.; i++)
				{
					IL_124:
					num2 = 18;
					A_2[A_3, i].Value = RuntimeHelpers.GetObjectValue(A_0[A_1, i].Value);
					IL_149:
					num2 = 19;
					A_2[A_3, i].Style = A_0[A_1, i].Style;
					IL_169:
					num2 = 20;
					A_2[A_3, i].Hyperlink = A_0[A_1, i].Hyperlink;
					IL_189:
					num2 = 21;
					A_2[A_3, i].Formula = A_0[A_1, i].Formula;
					IL_1A9:
					num2 = 22;
				}
				IL_1BB:
				num2 = 23;
				int ooooo0O.__OOOO.2 = this.OOOOO0O.__OOOO.;
				for (int j = 1; j <= ooooo0O.__OOOO.2; j++)
				{
					IL_1CE:
					num2 = 24;
					if (Operators.CompareString(A_2[A_2.Rows.Count - 1, j].Formula, "", true) <= 0)
					{
						IL_1FC:
						num2 = 26;
						if (A_2[A_2.Rows.Count - 1, j] != null && !(A_2[A_2.Rows.Count - 1, j].Value is XLPictureShape))
						{
							IL_23D:
							num2 = 28;
							string text = A_2[A_2.Rows.Count - 1, j].Text.Trim(new char[]
							{
								' ',
								'\n',
								'\r'
							});
							IL_272:
							num2 = 29;
							object obj = null;
							IL_278:
							num2 = 30;
							if (Operators.CompareString(text, "", true) > 0)
							{
								IL_28E:
								num2 = 31;
								if (text.StartsWith("<") && text.EndsWith(">") && text.Length >= 3)
								{
									IL_2C0:
									num2 = 32;
									A_2[A_2.Rows.Count - 1, j].Value = null;
									IL_2DE:
									num2 = 33;
									text = text.Substring(1, text.Length - 2);
									IL_2F4:
									num2 = 34;
									if (this.Marks.ContainsKey(text))
									{
										IL_306:
										num2 = 35;
										obj = RuntimeHelpers.GetObjectValue(this.Marks[text]);
									}
									else
									{
										IL_322:
										num2 = 37;
										if (Operators.CompareString(text, "index", true) == 0 && A_4 != null)
										{
											IL_338:
											num2 = 38;
											obj = A_5 + 1;
										}
										else
										{
											for (;;)
											{
												IL_34B:
												num2 = 41;
												int num3 = text.IndexOf("*[");
												IL_35C:
												num2 = 42;
												int num4 = text.IndexOf("]*");
												IL_36D:
												num2 = 43;
												if (num3 < 0 || num4 <= num3)
												{
													break;
												}
												IL_381:
												num2 = 44;
												string a_ = text.Substring(num3 + 1, num4 - num3);
												IL_396:
												num2 = 45;
												object objectValue = RuntimeHelpers.GetObjectValue(this.O__0__oO.oOoo.(a_, A_4, A_5, A_6, A_7));
												IL_3B0:
												num2 = 46;
												string text2;
												if (objectValue == null)
												{
													IL_3B7:
													num2 = 47;
													text2 = "";
												}
												else
												{
													IL_3C3:
													num2 = 49;
													text2 = objectValue.ToString();
													IL_3CF:
													num2 = 50;
													if (objectValue is string)
													{
														IL_3DB:
														num2 = 51;
														text2 = "\"" + text2 + "\"";
													}
													else
													{
														IL_3F3:
														num2 = 53;
														if (objectValue is DateTime)
														{
															IL_3FF:
															num2 = 54;
															text2 = "#" + text2 + "#";
														}
													}
												}
												IL_415:
												num2 = 55;
												text = text.Remove(num3, num4 - num3 + 2);
												IL_42A:
												num2 = 56;
												text = text.Insert(num3, text2);
												IL_43A:
												num2 = 57;
												num3 = text.IndexOf("*[");
												IL_44B:
												num2 = 58;
												num4 = text.IndexOf("]*");
											}
											IL_461:
											num2 = 62;
											if (A_4 != null)
											{
												IL_468:
												num2 = 63;
												obj = RuntimeHelpers.GetObjectValue(OO_00oOO.Eval2(text, new DataRow(A_4)));
											}
											else
											{
												IL_485:
												num2 = 65;
												obj = RuntimeHelpers.GetObjectValue(OO_00oOO.Eval2(text));
											}
										}
									}
								}
								else
								{
									IL_49B:
									num2 = 67;
									if (text.StartsWith("[") && text.EndsWith("]") && text.Length >= 3)
									{
										for (;;)
										{
											IL_4CD:
											num2 = 69;
											int num5 = text.IndexOf("<*");
											IL_4DE:
											num2 = 70;
											int num6 = text.IndexOf("*>");
											IL_4EF:
											num2 = 71;
											if (num5 < 0 || num6 <= num5)
											{
												break;
											}
											IL_503:
											num2 = 72;
											string expr = text.Substring(num5 + 2, num6 - num5 - 2);
											IL_51A:
											num2 = 73;
											object objectValue2;
											if (A_4 != null)
											{
												IL_521:
												num2 = 74;
												objectValue2 = RuntimeHelpers.GetObjectValue(OO_00oOO.Eval2(expr, new DataRow(A_4)));
											}
											else
											{
												IL_53B:
												num2 = 76;
												objectValue2 = RuntimeHelpers.GetObjectValue(OO_00oOO.Eval2(expr));
											}
											IL_54C:
											num2 = 77;
											text = text.Remove(num5, num6 - num5 + 2);
											IL_561:
											num2 = 78;
											if (objectValue2 != null)
											{
												IL_568:
												num2 = 79;
												text = text.Insert(num5, objectValue2.ToString());
											}
											IL_57D:
											num2 = 80;
											num5 = text.IndexOf("<*");
											IL_58E:
											num2 = 81;
											num6 = text.IndexOf("*>");
										}
										IL_5A4:
										num2 = 85;
										A_2[A_2.Rows.Count - 1, j].Value = null;
										IL_5C2:
										num2 = 86;
										obj = RuntimeHelpers.GetObjectValue(this.O__0__oO.oOoo.(text, A_4, A_5, A_6, A_7));
									}
								}
								IL_5DC:
								num2 = 87;
								if (obj != null)
								{
									IL_5E3:
									num2 = 88;
									A_2[A_2.Rows.Count - 1, j].Value = RuntimeHelpers.GetObjectValue(obj);
								}
							}
						}
					}
					IL_607:
					num2 = 89;
				}
				IL_619:
				goto IL_7D3;
				IL_61E:
				int num7 = num8 + 1;
				num8 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num7);
				IL_794:
				goto IL_7C8;
				IL_796:
				num8 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_7A6:;
			}
			catch when (endfilter(obj2 is Exception & num != 0 & num8 == 0))
			{
				Exception ex = (Exception)obj3;
				goto IL_796;
			}
			IL_7C8:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_7D3:
			if (num8 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x060052DA RID: 21210 RVA: 0x00251560 File Offset: 0x0024F760
		private object <<EMPTY_NAME>>(string A_0, DataRow A_1, int A_2, List<DataRow> A_3, List<DataRow> A_4)
		{
			int num;
			object result;
			int num15;
			object obj4;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				object obj = null;
				IL_0C:
				num2 = 3;
				A_0 = A_0.Substring(1, A_0.Length - 2);
				IL_1F:
				num2 = 4;
				if (!A_0.StartsWith("!"))
				{
					goto IL_6E;
				}
				IL_2E:
				num2 = 5;
				A_0 = A_0.Substring(1);
				IL_39:
				num2 = 6;
				if (!OO_00oOO.Vars.VariableTable.Columns.Contains(A_0))
				{
					goto IL_19B0;
				}
				IL_55:
				num2 = 7;
				obj = RuntimeHelpers.GetObjectValue(OO_00oOO.Vars[A_0]);
				goto IL_19B0;
				IL_6E:
				num2 = 9;
				if (!A_0.StartsWith("#"))
				{
					goto IL_274;
				}
				IL_81:
				num2 = 10;
				A_0 = A_0.Substring(1);
				IL_8D:
				num2 = 11;
				string[] array = A_0.Split(new char[]
				{
					','
				});
				IL_A3:
				num2 = 12;
				if (array.Length != 2 || !this.o_o_o_._o..ContainsKey(array[0]))
				{
					goto IL_19B0;
				}
				IL_C4:
				num2 = 13;
				string text = array[1].Trim();
				IL_D2:
				num2 = 14;
				string text2 = array[0];
				IL_DB:
				num2 = 15;
				array = text.Split(new char[]
				{
					'(',
					')'
				}, StringSplitOptions.RemoveEmptyEntries);
				IL_F8:
				num2 = 16;
				if (array.Length != 2 || !this.o_o_o_._o.[text2].BaseTable.Columns.Contains(array[1]))
				{
					goto IL_19B0;
				}
				IL_12A:
				num2 = 17;
				System.Data.DataTable dataTable = new System.Data.DataTable();
				IL_134:
				num2 = 18;
				dataTable.Columns.Add(array[1], this.o_o_o_._o.[text2].BaseTable.Columns[array[1]].DataType);
				IL_16D:
				num2 = 19;
				List<DataRow>.Enumerator enumerator = this.o_o_o_._o.[text2].GetEnumerator();
				while (enumerator.MoveNext())
				{
					DataRow dataRow = enumerator.Current;
					IL_18F:
					num2 = 20;
					dataTable.Rows.Add(dataTable.NewRow());
					IL_1A5:
					num2 = 21;
					dataTable.Rows[dataTable.Rows.Count - 1][0] = RuntimeHelpers.GetObjectValue(dataRow[array[1]]);
					IL_1D8:
					num2 = 22;
				}
				IL_1E4:
				num2 = 23;
				((IDisposable)enumerator).Dispose();
				IL_1F4:
				num2 = 24;
				if (!text.StartsWith(":"))
				{
					goto IL_257;
				}
				IL_205:
				num2 = 25;
				text = text.Substring(1);
				IL_212:
				num2 = 26;
				obj = RuntimeHelpers.GetObjectValue(dataTable.Compute(text, ""));
				IL_22A:
				num2 = 27;
				string text3 = "";
				IL_234:
				num2 = 28;
				O00O0_oo_.Ooo_Oo.O0ooO.(Conversion.Val(RuntimeHelpers.GetObjectValue(obj)), ref text3);
				IL_24B:
				num2 = 29;
				obj = text3;
				goto IL_19B0;
				IL_257:
				num2 = 31;
				obj = RuntimeHelpers.GetObjectValue(dataTable.Compute(text, ""));
				goto IL_19B0;
				IL_274:
				num2 = 33;
				if (!A_0.StartsWith("$"))
				{
					goto IL_3EB;
				}
				IL_287:
				num2 = 34;
				A_0 = A_0.Substring(1);
				IL_293:
				num2 = 35;
				string[] array2 = A_0.Split(new char[]
				{
					','
				});
				IL_2A9:
				num2 = 36;
				string text4 = array2[0];
				IL_2B2:
				num2 = 37;
				string text5 = array2[1].Trim();
				IL_2C0:
				num2 = 38;
				string filter = "";
				IL_2CA:
				num2 = 39;
				if (array2.Length != 3)
				{
					goto IL_2DD;
				}
				IL_2D4:
				num2 = 40;
				filter = array2[2];
				IL_2DD:
				num2 = 41;
				if (!text5.StartsWith(":"))
				{
					goto IL_301;
				}
				IL_2EE:
				num2 = 42;
				bool flag = true;
				IL_2F4:
				num2 = 43;
				text5 = text5.Substring(1);
				IL_301:
				num2 = 44;
				if (!this.o_o_o_._o..Contains(text4))
				{
					goto IL_335;
				}
				IL_313:
				num2 = 45;
				obj = RuntimeHelpers.GetObjectValue(this.o_o_o_._o.[text4].Compute(text5, filter));
				goto IL_399;
				IL_335:
				num2 = 47;
				if (!this.DataTables.Contains(text4))
				{
					goto IL_369;
				}
				IL_347:
				num2 = 48;
				obj = RuntimeHelpers.GetObjectValue(this.DataTables[text4].Compute(text5, filter));
				goto IL_399;
				IL_369:
				num2 = 50;
				if (!OO_00oOO.Tables.get_Contains(text4))
				{
					goto IL_399;
				}
				IL_37A:
				num2 = 51;
				obj = RuntimeHelpers.GetObjectValue(OO_00oOO.Tables[text4].Compute(text5, filter));
				IL_399:
				num2 = 52;
				if (obj != DBNull.Value && obj != null)
				{
					goto IL_3B4;
				}
				IL_3A9:
				num2 = 53;
				obj = 0;
				IL_3B4:
				num2 = 54;
				if (!flag)
				{
					goto IL_19B0;
				}
				IL_3BE:
				num2 = 55;
				string text6 = "";
				IL_3C8:
				num2 = 56;
				O00O0_oo_.Ooo_Oo.O0ooO.(Conversion.Val(RuntimeHelpers.GetObjectValue(obj)), ref text6);
				IL_3DF:
				num2 = 57;
				obj = text6;
				goto IL_19B0;
				IL_3EB:
				num2 = 59;
				if (!A_0.StartsWith("%"))
				{
					goto IL_891;
				}
				IL_3FE:
				num2 = 60;
				A_0 = A_0.Substring(1).Trim();
				IL_40F:
				num2 = 61;
				string text7 = "";
				IL_419:
				num2 = 62;
				string text8 = "";
				IL_423:
				num2 = 63;
				if (A_3 == null)
				{
					goto IL_59E;
				}
				IL_42D:
				num2 = 64;
				if (A_3.Count <= 0)
				{
					goto IL_83F;
				}
				IL_43D:
				num2 = 65;
				string[] array3 = A_0.Split(new char[]
				{
					'(',
					')'
				}, StringSplitOptions.RemoveEmptyEntries);
				IL_459:
				num2 = 66;
				array3[1] = array3[1].Trim(new char[]
				{
					'[',
					']'
				});
				IL_479:
				num2 = 67;
				if (array3.Length != 2 || !A_3[0].Table.Columns.Contains(array3[1]))
				{
					goto IL_83F;
				}
				IL_4A6:
				num2 = 68;
				System.Data.DataTable dataTable2 = new System.Data.DataTable();
				IL_4B0:
				num2 = 69;
				dataTable2.Columns.Add(array3[1], A_3[0].Table.Columns[array3[1]].DataType);
				IL_4E4:
				num2 = 70;
				List<DataRow>.Enumerator enumerator2 = A_3.GetEnumerator();
				while (enumerator2.MoveNext())
				{
					DataRow dataRow2 = enumerator2.Current;
					IL_4FB:
					num2 = 71;
					dataTable2.Rows.Add(dataTable2.NewRow());
					IL_511:
					num2 = 72;
					dataTable2.Rows[dataTable2.Rows.Count - 1][0] = RuntimeHelpers.GetObjectValue(dataRow2[array3[1]]);
					IL_544:
					num2 = 73;
				}
				IL_550:
				num2 = 74;
				((IDisposable)enumerator2).Dispose();
				IL_560:
				num2 = 75;
				if (!A_0.StartsWith(":"))
				{
					goto IL_582;
				}
				IL_570:
				num2 = 76;
				bool flag2 = true;
				IL_576:
				num2 = 77;
				A_0 = A_0.Substring(1);
				IL_582:
				num2 = 78;
				obj = RuntimeHelpers.GetObjectValue(dataTable2.Compute(A_0, ""));
				goto IL_83F;
				IL_59E:
				num2 = 80;
				if (A_1 == null)
				{
					goto IL_6B5;
				}
				IL_5A7:
				num2 = 81;
				string[] array4 = A_0.Split(new char[]
				{
					','
				});
				IL_5BD:
				num2 = 82;
				if (!A_1.Table.DataSet.Tables.Contains(array4[0]) || array4.Length < 2)
				{
					goto IL_83F;
				}
				IL_5E8:
				num2 = 83;
				text8 = OooOOoOOo.oOooo_.OO_0o0.(A_1, array4[0]);
				IL_5F7:
				num2 = 84;
				if (array4.Length != 3)
				{
					goto IL_60A;
				}
				IL_601:
				num2 = 85;
				text7 = array4[2];
				IL_60A:
				num2 = 86;
				if (Operators.CompareString(text8, "", true) <= 0)
				{
					goto IL_83F;
				}
				IL_620:
				num2 = 87;
				if (Operators.CompareString(text7, "", true) <= 0)
				{
					goto IL_644;
				}
				IL_633:
				num2 = 88;
				text7 += " And ";
				IL_644:
				num2 = 89;
				text7 += text8;
				IL_652:
				num2 = 90;
				string text9 = array4[1].Trim();
				IL_660:
				num2 = 91;
				if (!text9.StartsWith(":"))
				{
					goto IL_684;
				}
				IL_671:
				num2 = 92;
				flag2 = true;
				IL_677:
				num2 = 93;
				text9 = text9.Substring(1);
				IL_684:
				num2 = 94;
				obj = RuntimeHelpers.GetObjectValue(A_1.Table.DataSet.Tables[array4[0]].Compute(text9, text7));
				goto IL_83F;
				IL_6B5:
				num2 = 96;
				if (this.O__._O000_. == null)
				{
					goto IL_83F;
				}
				IL_6C3:
				num2 = 97;
				if (this.O__._O000_..Count <= 0)
				{
					goto IL_83F;
				}
				IL_6D7:
				num2 = 98;
				string[] array5 = A_0.Split(new char[]
				{
					'(',
					')'
				}, StringSplitOptions.RemoveEmptyEntries);
				IL_6F3:
				num2 = 99;
				array5[1] = array5[1].Trim(new char[]
				{
					'[',
					']'
				});
				IL_713:
				num2 = 100;
				if (array5.Length != 2 || !this.O__._O000_.[0].Table.Columns.Contains(array5[1]))
				{
					goto IL_83F;
				}
				IL_744:
				num2 = 101;
				System.Data.DataTable dataTable3 = new System.Data.DataTable();
				IL_74E:
				num2 = 102;
				dataTable3.Columns.Add(array5[1], this.O__._O000_.[0].Table.Columns[array5[1]].DataType);
				IL_786:
				num2 = 103;
				List<DataRow>.Enumerator enumerator3 = this.O__._O000_..GetEnumerator();
				while (enumerator3.MoveNext())
				{
					DataRow dataRow3 = enumerator3.Current;
					IL_7A1:
					num2 = 104;
					dataTable3.Rows.Add(dataTable3.NewRow());
					IL_7B7:
					num2 = 105;
					dataTable3.Rows[dataTable3.Rows.Count - 1][0] = RuntimeHelpers.GetObjectValue(dataRow3[array5[1]]);
					IL_7EA:
					num2 = 106;
				}
				IL_7F6:
				num2 = 107;
				((IDisposable)enumerator3).Dispose();
				IL_806:
				num2 = 108;
				if (!A_0.StartsWith(":"))
				{
					goto IL_828;
				}
				IL_816:
				num2 = 109;
				flag2 = true;
				IL_81C:
				num2 = 110;
				A_0 = A_0.Substring(1);
				IL_828:
				num2 = 111;
				obj = RuntimeHelpers.GetObjectValue(dataTable3.Compute(A_0, ""));
				IL_83F:
				num2 = 112;
				if (obj != DBNull.Value && obj != null)
				{
					goto IL_85A;
				}
				IL_84F:
				num2 = 113;
				obj = 0;
				IL_85A:
				num2 = 114;
				if (!flag2)
				{
					goto IL_19B0;
				}
				IL_864:
				num2 = 115;
				string text10 = "";
				IL_86E:
				num2 = 116;
				O00O0_oo_.Ooo_Oo.O0ooO.(Conversion.Val(RuntimeHelpers.GetObjectValue(obj)), ref text10);
				IL_885:
				num2 = 117;
				obj = text10;
				goto IL_19B0;
				IL_891:
				num2 = 119;
				if ((A_1 == null || !A_0.StartsWith("&")) && !A_0.StartsWith("&&"))
				{
					goto IL_D3D;
				}
				IL_8B4:
				num2 = 120;
				A_0 = A_0.Substring(1);
				IL_8C0:
				num2 = 121;
				string[] array6 = A_0.Split(new char[]
				{
					','
				});
				IL_8D6:
				num2 = 122;
				Image image = null;
				IL_8DC:
				num2 = 123;
				if (!array6[0].StartsWith("&"))
				{
					goto IL_913;
				}
				IL_8EF:
				num2 = 124;
				array6[0] = array6[0].Substring(1);
				IL_900:
				num2 = 125;
				image = OO_00oOO.GetImage(array6[0]);
				goto IL_BC5;
				IL_913:
				num2 = 127;
				if (array6[0].IndexOf("+") <= 0)
				{
					goto IL_AC4;
				}
				IL_92A:
				num2 = 128;
				int num3;
				if (!int.TryParse(array6[0].Substring(array6[0].IndexOf("+") + 1), out num3))
				{
					goto IL_BC5;
				}
				IL_955:
				num2 = 129;
				array6[0] = array6[0].Substring(0, array6[0].IndexOf("+"));
				IL_977:
				num2 = 130;
				if (array6[0].IndexOf("&") <= 0)
				{
					goto IL_9D7;
				}
				IL_98E:
				num2 = 131;
				int num4;
				int.TryParse(array6[0].Substring(array6[0].IndexOf("&") + 1), out num4);
				IL_9B5:
				num2 = 132;
				array6[0] = array6[0].Substring(0, array6[0].IndexOf("&"));
				IL_9D7:
				num2 = 133;
				if (A_2 + num3 > A_4.Count - 1)
				{
					goto IL_BC5;
				}
				IL_9EF:
				num2 = 134;
				if (!this.o.0ooOOOOoOO0..oO_o_00.0__o.(A_1, A_4[A_2 + num3]))
				{
					goto IL_BC5;
				}
				IL_A11:
				num2 = 135;
				if (!A_1.Table.Columns.Contains(array6[0]))
				{
					goto IL_BC5;
				}
				IL_A30:
				num2 = 136;
				string[] array7 = A_4[A_2 + num3][array6[0]].ToString().Split(new char[]
				{
					'\n',
					'\r'
				}, StringSplitOptions.RemoveEmptyEntries);
				IL_A67:
				num2 = 137;
				if (array7.Length - 1 < num4)
				{
					goto IL_BC5;
				}
				IL_A7A:
				num2 = 138;
				string remoteImageFile = ooO_o.GetRemoteImageFile(array7[num4], this.o_o_o_._o.[A_1.Table.TableName].DataCols[array6[0]]);
				IL_AB0:
				num2 = 139;
				image = OO_00oOO.GetImage(remoteImageFile);
				goto IL_BC5;
				IL_AC4:
				num2 = 141;
				if (array6[0].IndexOf("&") <= 0)
				{
					goto IL_B24;
				}
				IL_ADB:
				num2 = 142;
				int.TryParse(array6[0].Substring(array6[0].IndexOf("&") + 1), out num4);
				IL_B02:
				num2 = 143;
				array6[0] = array6[0].Substring(0, array6[0].IndexOf("&"));
				IL_B24:
				num2 = 144;
				if (!A_1.Table.Columns.Contains(array6[0]))
				{
					goto IL_BC5;
				}
				IL_B43:
				num2 = 145;
				string[] array8 = A_1[array6[0]].ToString().Split(new char[]
				{
					'\n',
					'\r'
				}, StringSplitOptions.RemoveEmptyEntries);
				IL_B70:
				num2 = 146;
				if (array8.Length - 1 < num4)
				{
					goto IL_BC5;
				}
				IL_B80:
				num2 = 147;
				string remoteImageFile2 = ooO_o.GetRemoteImageFile(array8[num4], this.o_o_o_._o.[A_1.Table.TableName].DataCols[array6[0]]);
				IL_BB6:
				num2 = 148;
				image = OO_00oOO.GetImage(remoteImageFile2);
				IL_BC5:
				num2 = 149;
				if (image != null)
				{
					goto IL_BDC;
				}
				IL_BCF:
				num2 = 150;
				result = null;
				goto IL_19B9;
				IL_BDC:
				num2 = 151;
				if (array6.Length != 1)
				{
					goto IL_BF8;
				}
				IL_BE9:
				num2 = 152;
				obj = image;
				goto IL_19B0;
				IL_BF8:
				num2 = 154;
				if (array6.Length != 3)
				{
					goto IL_C4E;
				}
				IL_C05:
				num2 = 155;
				int a_;
				if (!int.TryParse(array6[1], out a_))
				{
					goto IL_19B0;
				}
				IL_C1B:
				num2 = 156;
				int a_2;
				if (!int.TryParse(array6[2], out a_2))
				{
					goto IL_19B0;
				}
				IL_C31:
				num2 = 157;
				obj = new Picture(image, a_, a_2).OoO._0_O.;
				goto IL_19B0;
				IL_C4E:
				num2 = 159;
				if (array6.Length != 5)
				{
					goto IL_19B0;
				}
				IL_C5E:
				num2 = 160;
				int a_3;
				if (!int.TryParse(array6[1], out a_3))
				{
					goto IL_19B0;
				}
				IL_C74:
				num2 = 161;
				int a_4;
				if (!int.TryParse(array6[2], out a_4))
				{
					goto IL_19B0;
				}
				IL_C8A:
				num2 = 162;
				int num5;
				if (!int.TryParse(array6[3], out num5))
				{
					goto IL_19B0;
				}
				IL_CA0:
				num2 = 163;
				int num6;
				if (!int.TryParse(array6[4], out num6))
				{
					goto IL_19B0;
				}
				IL_CB6:
				num2 = 164;
				if (num6 != -1 || num5 <= 0)
				{
					goto IL_CE9;
				}
				IL_CC6:
				num2 = 165;
				num6 = (int)Math.Round((double)image.Height / (double)image.Width * (double)num5);
				IL_CE9:
				num2 = 166;
				if (num5 != -1 || num6 <= 0)
				{
					goto IL_D1C;
				}
				IL_CF9:
				num2 = 167;
				num5 = (int)Math.Round((double)image.Width / (double)image.Height * (double)num6);
				IL_D1C:
				num2 = 168;
				obj = new Picture(image, a_3, a_4, num5, num6).OoO._0_O.;
				goto IL_19B0;
				IL_D3D:
				num2 = 170;
				if (!A_0.StartsWith("@") || A_0.IndexOf(",") <= 0)
				{
					goto IL_11F6;
				}
				IL_D64:
				num2 = 171;
				string[] array9 = A_0.Split(new char[]
				{
					','
				});
				IL_D7D:
				num2 = 172;
				string text11 = array9[0].Trim().Substring(1);
				IL_D94:
				num2 = 173;
				string text12 = array9[1].Trim();
				IL_DA5:
				num2 = 174;
				int num7 = -1;
				IL_DAE:
				num2 = 175;
				string text13 = null;
				IL_DB7:
				num2 = 176;
				object obj2 = null;
				IL_DC0:
				num2 = 177;
				if (!text12.StartsWith("&"))
				{
					goto IL_E43;
				}
				IL_DD4:
				num2 = 178;
				bool flag3 = true;
				IL_DDD:
				num2 = 179;
				text12 = text12.Substring(1);
				IL_DED:
				num2 = 180;
				if (text12.IndexOf("&") <= 0)
				{
					goto IL_E70;
				}
				IL_E02:
				num2 = 181;
				int num8;
				int.TryParse(text12.Substring(text12.IndexOf("&") + 1), out num8);
				IL_E25:
				num2 = 182;
				text12 = text12.Substring(0, text12.IndexOf("&"));
				goto IL_E70;
				IL_E43:
				num2 = 184;
				if (!text12.StartsWith(":"))
				{
					goto IL_E70;
				}
				IL_E57:
				num2 = 185;
				bool flag4 = true;
				IL_E60:
				num2 = 186;
				text12 = text12.Substring(1);
				IL_E70:
				num2 = 187;
				if (array9.Length < 3)
				{
					goto IL_E99;
				}
				IL_E7D:
				num2 = 188;
				if (int.TryParse(array9[2], out num7))
				{
					goto IL_E99;
				}
				IL_E90:
				num2 = 189;
				num7 = -1;
				IL_E99:
				num2 = 190;
				if (!OO_00oOO.Tables.get_Contains(text11) || !OO_00oOO.Tables[text11].Cols.Contains(text12))
				{
					goto IL_FEB;
				}
				IL_ECD:
				num2 = 191;
				if (num7 != -1)
				{
					goto IL_F41;
				}
				IL_ED8:
				num2 = 192;
				if (OO_00oOO.Tables[text11].Current == null)
				{
					goto IL_FEB;
				}
				IL_EF4:
				num2 = 193;
				if (OO_00oOO.Tables[text11].Current.get_IsNull(text12))
				{
					goto IL_FEB;
				}
				IL_F17:
				num2 = 194;
				obj2 = RuntimeHelpers.GetObjectValue(OO_00oOO.Tables[text11].Current[text12]);
				goto IL_FEB;
				IL_F41:
				num2 = 196;
				if (!array9[2].StartsWith("+"))
				{
					goto IL_F73;
				}
				IL_F57:
				num2 = 197;
				num7 = OO_00oOO.Tables[text11].Position + num7;
				IL_F73:
				num2 = 198;
				if (num7 < 0 || num7 >= OO_00oOO.Tables[text11].Rows.Count)
				{
					goto IL_FEB;
				}
				IL_F98:
				num2 = 199;
				if (OO_00oOO.Tables[text11].Rows[num7].get_IsNull(text12))
				{
					goto IL_FEB;
				}
				IL_FBF:
				num2 = 200;
				obj2 = RuntimeHelpers.GetObjectValue(OO_00oOO.Tables[text11].Rows[num7][text12]);
				IL_FEB:
				num2 = 201;
				if (obj2 == null)
				{
					goto IL_19B0;
				}
				IL_FF8:
				num2 = 202;
				if (flag3)
				{
					goto IL_105E;
				}
				IL_1002:
				num2 = 203;
				obj = RuntimeHelpers.GetObjectValue(obj2);
				IL_1011:
				num2 = 204;
				if (!flag4)
				{
					goto IL_19B0;
				}
				IL_101E:
				num2 = 205;
				string text14 = "";
				IL_102B:
				num2 = 206;
				double a_5 = Conversion.Val(RuntimeHelpers.GetObjectValue(obj));
				IL_103F:
				num2 = 207;
				O00O0_oo_.Ooo_Oo.O0ooO.(a_5, ref text14);
				IL_104F:
				num2 = 208;
				obj = text14;
				goto IL_19B0;
				IL_105E:
				num2 = 210;
				text13 = obj2.ToString();
				IL_106D:
				num2 = 211;
				Image image2 = null;
				IL_1076:
				num2 = 212;
				string[] array10 = text13.Split(new char[]
				{
					'\n',
					'\r'
				}, StringSplitOptions.RemoveEmptyEntries);
				IL_1096:
				num2 = 213;
				if (array10.Length - 1 < num8)
				{
					goto IL_10E4;
				}
				IL_10A6:
				num2 = 214;
				string remoteImageFile3 = ooO_o.GetRemoteImageFile(array10[num8], OO_00oOO.Tables[text11].DataTable.DataCols[text12]);
				IL_10D5:
				num2 = 215;
				image2 = OO_00oOO.GetImage(remoteImageFile3);
				IL_10E4:
				num2 = 216;
				if (image2 != null)
				{
					goto IL_10FB;
				}
				IL_10EE:
				num2 = 217;
				result = null;
				goto IL_19B9;
				IL_10FB:
				num2 = 218;
				if (array9.Length > 3)
				{
					goto IL_1117;
				}
				IL_1108:
				num2 = 219;
				obj = image2;
				goto IL_19B0;
				IL_1117:
				num2 = 221;
				if (array9.Length != 5)
				{
					goto IL_116D;
				}
				IL_1124:
				num2 = 222;
				int a_6;
				if (!int.TryParse(array9[3], out a_6))
				{
					goto IL_19B0;
				}
				IL_113A:
				num2 = 223;
				int a_7;
				if (!int.TryParse(array9[4], out a_7))
				{
					goto IL_19B0;
				}
				IL_1150:
				num2 = 224;
				obj = new Picture(image2, a_6, a_7).OoO._0_O.;
				goto IL_19B0;
				IL_116D:
				num2 = 226;
				if (array9.Length != 7)
				{
					goto IL_19B0;
				}
				IL_117D:
				num2 = 227;
				int a_8;
				if (!int.TryParse(array9[3], out a_8))
				{
					goto IL_19B0;
				}
				IL_1193:
				num2 = 228;
				int a_9;
				if (!int.TryParse(array9[4], out a_9))
				{
					goto IL_19B0;
				}
				IL_11A9:
				num2 = 229;
				int a_10;
				if (!int.TryParse(array9[5], out a_10))
				{
					goto IL_19B0;
				}
				IL_11BF:
				num2 = 230;
				int a_11;
				if (!int.TryParse(array9[6], out a_11))
				{
					goto IL_19B0;
				}
				IL_11D5:
				num2 = 231;
				obj = new Picture(image2, a_8, a_9, a_10, a_11).OoO._0_O.;
				goto IL_19B0;
				IL_11F6:
				num2 = 233;
				if (A_1 == null || A_0.IndexOf(",") <= 0)
				{
					goto IL_17D1;
				}
				IL_1213:
				num2 = 234;
				string[] array11 = A_0.Split(new char[]
				{
					','
				});
				IL_122C:
				num2 = 235;
				string text15 = array11[1].Trim();
				IL_123D:
				num2 = 236;
				string[] array12 = array11[0].Split(new char[]
				{
					'.'
				});
				IL_1259:
				num2 = 237;
				DataRow dataRow4 = A_1;
				IL_1262:
				num2 = 238;
				if (!text15.StartsWith("&"))
				{
					goto IL_1291;
				}
				IL_1276:
				num2 = 239;
				text15 = text15.Substring(1);
				IL_1286:
				num2 = 240;
				bool flag5 = true;
				goto IL_12BE;
				IL_1291:
				num2 = 242;
				if (!text15.StartsWith(":"))
				{
					goto IL_12BE;
				}
				IL_12A5:
				num2 = 243;
				text15 = text15.Substring(1);
				IL_12B5:
				num2 = 244;
				bool flag6 = true;
				IL_12BE:
				num2 = 245;
				int num9 = array12.Length - 1;
				bool flag7;
				for (int i = 0; i <= num9; i++)
				{
					IL_12D4:
					num2 = 246;
					string right = array12[i].Trim();
					IL_12E6:
					num2 = 247;
					flag7 = false;
					IL_12EF:
					num2 = 248;
					DataSet dataSet = dataRow4.Table.DataSet;
					IL_1303:
					num2 = 249;
					IEnumerator enumerator4 = dataSet.Relations.GetEnumerator();
					while (enumerator4.MoveNext())
					{
						object obj3 = enumerator4.Current;
						DataRelation dataRelation = (DataRelation)obj3;
						IL_1327:
						num2 = 250;
						if (Operators.CompareString(dataRelation.ParentTable.TableName, right, true) == 0 && Operators.CompareString(dataRelation.ChildTable.TableName, dataRow4.Table.TableName, true) == 0)
						{
							IL_1363:
							num2 = 251;
							flag7 = true;
							IL_136C:
							num2 = 252;
							dataRow4 = dataRow4.GetParentRow(dataRelation.RelationName);
							IL_1382:
							num2 = 253;
							if (dataRow4 == null)
							{
								break;
							}
						}
						IL_138C:
						num2 = 255;
					}
					IL_139E:
					num2 = 256;
					if (enumerator4 is IDisposable)
					{
						(enumerator4 as IDisposable).Dispose();
					}
					IL_13B9:
					num2 = 257;
					if (!flag7)
					{
						break;
					}
					IL_13C3:
					num2 = 259;
				}
				IL_13D8:
				num2 = 260;
				if (!flag7 || dataRow4 == null || dataRow4 == A_1)
				{
					goto IL_19B0;
				}
				IL_13F4:
				num2 = 261;
				if (text15.IndexOf("&") <= 0)
				{
					goto IL_1448;
				}
				IL_1409:
				num2 = 262;
				int num10;
				int.TryParse(text15.Substring(text15.IndexOf("&") + 1), out num10);
				IL_142C:
				num2 = 263;
				text15 = text15.Substring(0, text15.IndexOf("&"));
				IL_1448:
				num2 = 264;
				if (dataRow4.Table.Columns.Contains(text15))
				{
					goto IL_1470;
				}
				IL_1463:
				num2 = 265;
				result = null;
				goto IL_19B9;
				IL_1470:
				num2 = 266;
				if (!flag5)
				{
					goto IL_175A;
				}
				IL_147D:
				num2 = 267;
				Image image3 = null;
				IL_1486:
				num2 = 268;
				string[] array13 = dataRow4[text15].ToString().Split(new char[]
				{
					'\n',
					'\r'
				}, StringSplitOptions.RemoveEmptyEntries);
				IL_14B2:
				num2 = 269;
				if (array13.Length - 1 < num10)
				{
					goto IL_15E2;
				}
				IL_14C5:
				num2 = 270;
				string imageFile = "";
				IL_14D2:
				num2 = 271;
				if (!this.o_o_o_._o..Contains(dataRow4.Table.TableName))
				{
					goto IL_152B;
				}
				IL_14F1:
				num2 = 272;
				imageFile = ooO_o.GetRemoteImageFile(array13[num10], this.o_o_o_._o.[dataRow4.Table.TableName].DataCols[text15]);
				goto IL_15D3;
				IL_152B:
				num2 = 274;
				if (!this.DataTables.Contains(dataRow4.Table.TableName))
				{
					goto IL_1581;
				}
				IL_154A:
				num2 = 275;
				imageFile = ooO_o.GetRemoteImageFile(array13[num10], this.DataTables[dataRow4.Table.TableName].DataCols[text15]);
				goto IL_15D3;
				IL_1581:
				num2 = 277;
				if (!OO_00oOO.DataTables.Contains(dataRow4.Table.TableName))
				{
					goto IL_15D3;
				}
				IL_159F:
				num2 = 278;
				imageFile = ooO_o.GetRemoteImageFile(array13[num10], OO_00oOO.DataTables[dataRow4.Table.TableName].DataCols[text15]);
				IL_15D3:
				num2 = 279;
				image3 = OO_00oOO.GetImage(imageFile);
				IL_15E2:
				num2 = 280;
				if (image3 != null)
				{
					goto IL_15F9;
				}
				IL_15EC:
				num2 = 281;
				result = null;
				goto IL_19B9;
				IL_15F9:
				num2 = 282;
				if (array11.Length != 2)
				{
					goto IL_1615;
				}
				IL_1606:
				num2 = 283;
				obj = image3;
				goto IL_19B0;
				IL_1615:
				num2 = 285;
				if (array11.Length != 4)
				{
					goto IL_166B;
				}
				IL_1622:
				num2 = 286;
				int a_12;
				if (!int.TryParse(array11[2], out a_12))
				{
					goto IL_19B0;
				}
				IL_1638:
				num2 = 287;
				int a_13;
				if (!int.TryParse(array11[3], out a_13))
				{
					goto IL_19B0;
				}
				IL_164E:
				num2 = 288;
				obj = new Picture(image3, a_12, a_13).OoO._0_O.;
				goto IL_19B0;
				IL_166B:
				num2 = 290;
				if (array11.Length != 6)
				{
					goto IL_19B0;
				}
				IL_167B:
				num2 = 291;
				int a_14;
				if (!int.TryParse(array11[2], out a_14))
				{
					goto IL_19B0;
				}
				IL_1691:
				num2 = 292;
				int a_15;
				if (!int.TryParse(array11[3], out a_15))
				{
					goto IL_19B0;
				}
				IL_16A7:
				num2 = 293;
				int num11;
				if (!int.TryParse(array11[4], out num11))
				{
					goto IL_19B0;
				}
				IL_16BD:
				num2 = 294;
				int num12;
				if (!int.TryParse(array11[5], out num12))
				{
					goto IL_19B0;
				}
				IL_16D3:
				num2 = 295;
				if (num12 != -1 || num11 <= 0)
				{
					goto IL_1706;
				}
				IL_16E3:
				num2 = 296;
				num12 = (int)Math.Round((double)image3.Height / (double)image3.Width * (double)num11);
				IL_1706:
				num2 = 297;
				if (num11 != -1 || num12 <= 0)
				{
					goto IL_1739;
				}
				IL_1716:
				num2 = 298;
				num11 = (int)Math.Round((double)image3.Width / (double)image3.Height * (double)num12);
				IL_1739:
				num2 = 299;
				obj = new Picture(image3, a_14, a_15, num11, num12).OoO._0_O.;
				goto IL_19B0;
				IL_175A:
				num2 = 301;
				if (dataRow4.IsNull(text15))
				{
					goto IL_19B0;
				}
				IL_176E:
				num2 = 302;
				obj = RuntimeHelpers.GetObjectValue(dataRow4[text15]);
				IL_1784:
				num2 = 303;
				if (!flag6)
				{
					goto IL_19B0;
				}
				IL_1791:
				num2 = 304;
				string text16 = "";
				IL_179E:
				num2 = 305;
				double a_16 = Conversion.Val(RuntimeHelpers.GetObjectValue(obj));
				IL_17B2:
				num2 = 306;
				O00O0_oo_.Ooo_Oo.O0ooO.(a_16, ref text16);
				IL_17C2:
				num2 = 307;
				obj = text16;
				goto IL_19B0;
				IL_17D1:
				num2 = 309;
				if (A_1 == null || !A_0.StartsWith(":"))
				{
					goto IL_1883;
				}
				IL_17ED:
				num2 = 310;
				A_0 = A_0.Substring(1).Trim();
				IL_1801:
				num2 = 311;
				if (!A_1.Table.Columns.Contains(A_0))
				{
					goto IL_19B0;
				}
				IL_181D:
				num2 = 312;
				if (A_1.IsNull(A_0))
				{
					goto IL_19B0;
				}
				IL_182F:
				num2 = 313;
				obj = RuntimeHelpers.GetObjectValue(A_1[A_0]);
				IL_1843:
				num2 = 314;
				string text17 = "";
				IL_1850:
				num2 = 315;
				double a_17 = Conversion.Val(RuntimeHelpers.GetObjectValue(obj));
				IL_1864:
				num2 = 316;
				O00O0_oo_.Ooo_Oo.O0ooO.(a_17, ref text17);
				IL_1874:
				num2 = 317;
				obj = text17;
				goto IL_19B0;
				IL_1883:
				num2 = 319;
				if (A_1 == null)
				{
					goto IL_19B0;
				}
				IL_188F:
				num2 = 320;
				if (!A_1.Table.Columns.Contains(A_0))
				{
					goto IL_18D3;
				}
				IL_18A8:
				num2 = 321;
				if (A_1.IsNull(A_0))
				{
					goto IL_19B0;
				}
				IL_18BA:
				num2 = 322;
				obj = RuntimeHelpers.GetObjectValue(A_1[A_0]);
				goto IL_19B0;
				IL_18D3:
				num2 = 324;
				if (A_0.IndexOf("+") <= 0)
				{
					goto IL_19B0;
				}
				IL_18EA:
				num2 = 325;
				int num13;
				if (!int.TryParse(A_0.Substring(A_0.IndexOf("+") + 1), out num13))
				{
					goto IL_19B0;
				}
				IL_190F:
				num2 = 326;
				if (A_2 + num13 > A_4.Count - 1)
				{
					goto IL_19B0;
				}
				IL_1927:
				num2 = 327;
				if (!this.o.0ooOOOOoOO0..oO_o_00.0__o.(A_1, A_4[A_2 + num13]))
				{
					goto IL_19B0;
				}
				IL_1946:
				num2 = 328;
				A_0 = A_0.Substring(0, A_0.IndexOf("+"));
				IL_1960:
				num2 = 329;
				if (!A_1.Table.Columns.Contains(A_0))
				{
					goto IL_19B0;
				}
				IL_1979:
				num2 = 330;
				if (A_4[A_2 + num13].IsNull(A_0))
				{
					goto IL_19B0;
				}
				IL_1992:
				num2 = 331;
				obj = RuntimeHelpers.GetObjectValue(A_4[A_2 + num13][A_0]);
				IL_19B0:
				num2 = 332;
				result = obj;
				IL_19B9:
				goto IL_1F3F;
				IL_19BE:
				int num14 = num15 + 1;
				num15 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num14);
				IL_1F00:
				goto IL_1F34;
				IL_1F02:
				num15 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_1F12:;
			}
			catch when (endfilter(obj4 is Exception & num != 0 & num15 == 0))
			{
				Exception ex = (Exception)obj5;
				goto IL_1F02;
			}
			IL_1F34:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_1F3F:
			if (num15 != 0)
			{
				ProjectData.ClearProjectError();
			}
			return result;
		}

		// Token: 0x060052DB RID: 21211 RVA: 0x002534D4 File Offset: 0x002516D4
		private bool <<EMPTY_NAME>>(XLSheet A_0)
		{
			int num;
			bool result;
			int num9;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				IL_09:
				num2 = 3;
				List<string> list = new List<string>();
				IL_12:
				num2 = 4;
				this.o.O_oO..Clear();
				IL_1F:
				num2 = 5;
				this.O0oo._O0..Clear();
				IL_2C:
				num2 = 6;
				this.O__._O000_..Clear();
				IL_39:
				num2 = 7;
				this.o0O__oO0.00_..Clear();
				IL_46:
				num2 = 8;
				this.oO.o0__..Clear();
				IL_53:
				num2 = 9;
				this.O_.0o__O..Clear();
				IL_61:
				num2 = 10;
				this.o.0ooOOOOoOO0..Clear();
				IL_6F:
				num2 = 11;
				this.O__._O000_..Clear();
				IL_7D:
				num2 = 12;
				this.o.0ooOOOOoOO0..Clear();
				IL_8B:
				num2 = 13;
				this.O.0OO0Oo..Clear();
				IL_99:
				num2 = 14;
				this.o_o_o_._o..Clear();
				IL_A7:
				num2 = 15;
				this.O.0OO0Oo. = A_0.Rows.Count - 1;
				IL_BD:
				num2 = 16;
				this.OOOOO0O.__OOOO. = A_0.Columns.Count - 1;
				IL_D3:
				num2 = 17;
				int num3 = A_0.Columns.Count - 1;
				for (int i = 2; i <= num3; i++)
				{
					IL_EA:
					num2 = 18;
					string text = A_0[0, i].Text.Trim(new char[]
					{
						' ',
						'\r',
						'\n'
					});
					IL_113:
					num2 = 19;
					if (Operators.CompareString(text, "<End>", true) == 0)
					{
						IL_125:
						num2 = 20;
						this.OOOOO0O.__OOOO. = i - 1;
						break;
					}
					IL_134:
					num2 = 22;
				}
				IL_143:
				num2 = 23;
				this.OOOOO0O.__OOOO. = "";
				IL_151:
				num2 = 24;
				int num4 = A_0.Rows.Count - 1;
				for (int j = 0; j <= num4; j++)
				{
					IL_16B:
					num2 = 25;
					string text = A_0[j, 0].Text.Trim(new char[]
					{
						' ',
						'\r',
						'\n'
					});
					IL_194:
					num2 = 26;
					if (Operators.CompareString(text, "", true) > 0)
					{
						IL_1AA:
						num2 = 27;
						if (LikeOperator.LikeString(text, "<*>", CompareMethod.Text) && text.Length >= 3)
						{
							IL_1CC:
							num2 = 28;
							text = text.Substring(1, text.Length - 2);
							IL_1E2:
							num2 = 29;
							string[] array = text.Split(new char[]
							{
								','
							});
							IL_1F9:
							num2 = 30;
							if (this.o_o_o_._o..Contains(array[0]) || OO_00oOO.Tables.get_Contains(array[0]))
							{
								IL_220:
								num2 = 31;
								if (!this.o.O_oO..ContainsKey(array[0]))
								{
									IL_237:
									num2 = 32;
									this.o.O_oO..Add(array[0], j);
									IL_24B:
									num2 = 33;
									if (this.OOOOO0O.__OOOO. < A_0.Columns.Count - 1)
									{
										IL_266:
										num2 = 34;
										string text2 = A_0[j, this.OOOOO0O.__OOOO. + 1].Text.Trim(new char[]
										{
											' ',
											'\n',
											'\r'
										});
										IL_296:
										num2 = 35;
										if (Operators.CompareString(text2, "", true) > 0)
										{
											IL_2A9:
											num2 = 36;
											if (!this.O__._O000_..ContainsKey(array[0]))
											{
												IL_2BD:
												num2 = 37;
												this.O__._O000_..Add(array[0], text2.Trim(new char[]
												{
													'<',
													'>'
												}));
											}
										}
									}
									IL_2E6:
									num2 = 38;
									int num5 = array.Length - 1;
									for (int k = 1; k <= num5; k++)
									{
										IL_2F9:
										num2 = 39;
										int value;
										if (int.TryParse(array[k], out value))
										{
											IL_30A:
											num2 = 40;
											if (!this.oO.o0__..ContainsKey(array[0]))
											{
												IL_321:
												num2 = 41;
												this.oO.o0__..Add(array[0], value);
											}
										}
										else
										{
											IL_33A:
											num2 = 43;
											if (array[k].StartsWith("(") && array[k].EndsWith(")"))
											{
												IL_365:
												num2 = 44;
												array[k] = array[k].Substring(1, array[k].Length - 2);
												IL_384:
												num2 = 45;
												string[] array2 = array[k].Split(new char[]
												{
													'|'
												});
												IL_39E:
												num2 = 46;
												if (int.TryParse(array2[0], out value))
												{
													IL_3AE:
													num2 = 47;
													if (!this.oO.o0__..ContainsKey(array[0]))
													{
														IL_3C2:
														num2 = 48;
														this.oO.o0__..Add(array[0], value);
													}
												}
												IL_3D6:
												num2 = 49;
												if (array2.Length == 2)
												{
													IL_3E3:
													num2 = 50;
													if (int.TryParse(array2[1], out value))
													{
														IL_3F6:
														num2 = 51;
														if (!this.O__._O000_..ContainsKey(array[0]))
														{
															IL_40D:
															num2 = 52;
															this.O__._O000_..Add(array[0], value);
														}
													}
												}
											}
											else
											{
												IL_426:
												num2 = 54;
												if ((array[k].StartsWith("{") && array[k].EndsWith("}")) || array[k].StartsWith("@"))
												{
													IL_45C:
													num2 = 55;
													array[k] = array[k].Trim(new char[]
													{
														'{',
														'}',
														'@'
													});
													IL_47F:
													num2 = 56;
													if (int.TryParse(array[k], out value))
													{
														IL_490:
														num2 = 57;
														if (!this.O_.0o__O..ContainsKey(array[0]))
														{
															IL_4A4:
															num2 = 58;
															this.O_.0o__O..Add(array[0], value);
														}
													}
												}
												else
												{
													IL_4BA:
													num2 = 60;
													if (!this.o0O__oO0.00_..ContainsKey(array[0]))
													{
														IL_4CE:
														num2 = 61;
														this.o0O__oO0.00_..Add(array[0], array[1].Replace("|", ","));
													}
												}
											}
										}
										IL_4F3:
										num2 = 62;
									}
									IL_505:
									num2 = 63;
									if (Operators.CompareString(this.OOOOO0O.__OOOO., "", true) == 0)
									{
										IL_51B:
										num2 = 64;
										this.OOOOO0O.__OOOO. = array[0];
									}
									IL_528:
									num2 = 65;
									list.Add(array[0]);
									goto IL_84A;
								}
								IL_53B:
								num2 = 67;
								if (!this.O0oo._O0..ContainsKey(array[0]))
								{
									IL_54F:
									num2 = 68;
									this.O0oo._O0..Add(array[0], j);
									goto IL_84A;
								}
								IL_568:
								num2 = 70;
								MessageBox.Show("细节区定义错误，每个表只能在报表中有一个细节区！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Hand);
								IL_57E:
								num2 = 71;
								result = false;
							}
							else
							{
								IL_588:
								num2 = 73;
								if (Operators.CompareString(array[0], "HeaderRow", true) == 0 || Operators.CompareString(array[0], "FooterRow", true) == 0)
								{
									IL_5AD:
									num2 = 74;
									if (!this.o.O_oO..ContainsKey(array[0].ToLower()))
									{
										IL_5C6:
										num2 = 75;
										this.o.O_oO..Add(array[0].ToLower(), j);
										goto IL_84A;
									}
									IL_5E4:
									num2 = 77;
									if (!this.O0oo._O0..ContainsKey(array[0].ToLower()))
									{
										IL_600:
										num2 = 78;
										this.O0oo._O0..Add(array[0].ToLower(), j);
										goto IL_84A;
									}
									goto IL_84A;
								}
								else
								{
									IL_61E:
									num2 = 80;
									if (Operators.CompareString(array[0], "GroupHeader", true) == 0)
									{
										IL_635:
										num2 = 81;
										if (array.Length < 3)
										{
											goto IL_84A;
										}
										IL_642:
										num2 = 82;
										Book.oo0OO0_0o0O_O oo0OO0_0o0O_O = this.o.0ooOOOOoOO0..oo_OO.Oo_0O__0.(array[1], array[2]);
										IL_65A:
										num2 = 83;
										if (oo0OO0_0o0O_O == null)
										{
											IL_661:
											num2 = 84;
											oo0OO0_0o0O_O = this.o.0ooOOOOoOO0..oo_O.OoO0OOoo_.(array[1], array[2]);
											IL_679:
											num2 = 85;
											oo0OO0_0o0O_O.o_o_o_._o. = j;
										}
										else
										{
											IL_687:
											num2 = 87;
											oo0OO0_0o0O_O.oo_OO.Oo_0O__0. = j;
										}
										IL_693:
										num2 = 88;
										if (array.Length != 4)
										{
											goto IL_84A;
										}
										IL_6A0:
										num2 = 89;
										if (Operators.CompareString(array[3], "1", true) == 0)
										{
											IL_6B7:
											num2 = 90;
											oo0OO0_0o0O_O.oo_OO.Oo_0O__0. = true;
											goto IL_84A;
										}
										goto IL_84A;
									}
									else
									{
										IL_6C7:
										num2 = 92;
										if (Operators.CompareString(array[0], "GroupFooter", true) == 0)
										{
											IL_6DE:
											num2 = 93;
											if (array.Length < 3)
											{
												goto IL_84A;
											}
											IL_6EB:
											num2 = 94;
											Book.oo0OO0_0o0O_O oo0OO0_0o0O_O2 = this.O.0OO0Oo..oo_OO.Oo_0O__0.(array[1], array[2]);
											IL_703:
											num2 = 95;
											if (oo0OO0_0o0O_O2 == null)
											{
												IL_70A:
												num2 = 96;
												oo0OO0_0o0O_O2 = this.O.0OO0Oo..oo_O.OoO0OOoo_.(array[1], array[2]);
												IL_722:
												num2 = 97;
												oo0OO0_0o0O_O2.o_o_o_._o. = j;
											}
											else
											{
												IL_730:
												num2 = 99;
												oo0OO0_0o0O_O2.oo_OO.Oo_0O__0. = j;
											}
											IL_73C:
											num2 = 100;
											if (array.Length != 4)
											{
												goto IL_84A;
											}
											IL_749:
											num2 = 101;
											if (Operators.CompareString(array[3], "1", true) == 0)
											{
												IL_760:
												num2 = 102;
												oo0OO0_0o0O_O2.o_o_o_._o. = true;
												goto IL_84A;
											}
											goto IL_84A;
										}
										else
										{
											IL_770:
											num2 = 104;
											if (Operators.CompareString(array[0], "End", true) == 0)
											{
												IL_787:
												num2 = 105;
												this.O.0OO0Oo. = j - 1;
												IL_794:
												num2 = 106;
												int num6 = A_0.Columns.Count - 2;
												for (int l = 1; l <= num6; l++)
												{
													IL_7AB:
													num2 = 107;
													text = A_0[j, l].Text.Trim(new char[]
													{
														' ',
														'\r',
														'\n'
													});
													IL_7D5:
													num2 = 108;
													if (Operators.CompareString(text, "<M>", true) == 0)
													{
														IL_7E7:
														num2 = 109;
														this.o.0ooOOOOoOO0..Add(l);
													}
													else
													{
														IL_7F9:
														num2 = 111;
														if (Operators.CompareString(text, "<End>", true) == 0)
														{
															break;
														}
													}
													IL_80B:
													num2 = 113;
												}
												goto IL_84A;
											}
											IL_81C:
											num2 = 115;
											MessageBox.Show("细节区定义错误，表\"" + array[0] + "\"不存在，或已经被删除！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Hand);
											IL_840:
											num2 = 116;
											result = false;
										}
									}
								}
							}
							IL_CC7:
							goto IL_FC1;
						}
					}
					IL_84A:
					num2 = 117;
				}
				IL_85C:
				num2 = 118;
				if (this.O.0OO0Oo. != 0)
				{
					goto IL_87D;
				}
				IL_867:
				num2 = 119;
				this.O.0OO0Oo. = A_0.Rows.Count - 1;
				IL_87D:
				num2 = 120;
				if (this.OOOOO0O.__OOOO. != 0)
				{
					goto IL_89E;
				}
				IL_888:
				num2 = 121;
				this.OOOOO0O.__OOOO. = A_0.Columns.Count - 1;
				IL_89E:
				num2 = 122;
				Dictionary<string, int>.KeyCollection.Enumerator enumerator = this.O0oo._O0..Keys.GetEnumerator();
				while (enumerator.MoveNext())
				{
					string key = enumerator.Current;
					IL_8BE:
					num2 = 123;
					this.O.0OO0Oo. = Math.Max(this.O.0OO0Oo., this.O0oo._O0.[key]);
					IL_8DF:
					num2 = 124;
				}
				IL_8EB:
				num2 = 125;
				((IDisposable)enumerator).Dispose();
				IL_8FB:
				num2 = 126;
				Dictionary<string, int>.KeyCollection.Enumerator enumerator2 = this.o.O_oO..Keys.GetEnumerator();
				while (enumerator2.MoveNext())
				{
					string key2 = enumerator2.Current;
					IL_91B:
					num2 = 127;
					this.O.0OO0Oo. = Math.Max(this.O.0OO0Oo., this.o.O_oO.[key2]);
					IL_93C:
					num2 = 128;
				}
				IL_94B:
				num2 = 129;
				((IDisposable)enumerator2).Dispose();
				IL_95E:
				num2 = 130;
				List<string>.Enumerator enumerator3 = list.GetEnumerator();
				while (enumerator3.MoveNext())
				{
					string text3 = enumerator3.Current;
					IL_978:
					num2 = 131;
					if (!this.o_o_o_._o..Contains(text3))
					{
						IL_98D:
						num2 = 132;
						if (OO_00oOO.Tables.get_Contains(text3))
						{
							IL_9A1:
							num2 = 133;
							this.o_o_o_._o..add(text3, OO_00oOO.Tables[text3].DataTable);
						}
					}
					IL_9C5:
					num2 = 134;
				}
				IL_9D4:
				num2 = 135;
				((IDisposable)enumerator3).Dispose();
				IL_9E7:
				num2 = 136;
				if (list.Count <= 0)
				{
					goto IL_C9B;
				}
				IL_9FA:
				num2 = 137;
				int num7 = list.Count - 1;
				for (int m = 1; m <= num7; m++)
				{
					IL_A13:
					num2 = 138;
					bool flag = false;
					IL_A1C:
					num2 = 139;
					int n = m - 1;
					while (n >= 0)
					{
						IL_A2D:
						num2 = 140;
						string text4 = list[n];
						IL_A3E:
						num2 = 141;
						string text5 = list[m];
						IL_A4F:
						num2 = 142;
						if (this.O0oo._O0..ContainsKey(text4) && this.O0oo._O0..ContainsKey(text5) && this.o.O_oO.[text4] < this.o.O_oO.[text5] && this.O0oo._O0.[text4] > this.O0oo._O0.[text5])
						{
							IL_AB1:
							num2 = 143;
							if (OooOOoOOo.o0oo.0O00_o.(text4, text5, this.o_o_o_._o.[text4].BaseTable.DataSet))
							{
								IL_AD9:
								num2 = 144;
								flag = true;
								break;
							}
							IL_AE7:
							num2 = 146;
							if (this.Oo_.0_0O0__.(text4, text5))
							{
								IL_AFC:
								num2 = 147;
								result = true;
								goto IL_CC7;
							}
							break;
						}
						else
						{
							IL_B09:
							num2 = 150;
							if (this.O0oo._O0..ContainsKey(text4) && !this.O0oo._O0..ContainsKey(text5) && this.o.O_oO.[text4] < this.o.O_oO.[text5] && this.O0oo._O0.[text4] > this.o.O_oO.[text5])
							{
								IL_B6B:
								num2 = 151;
								if (OooOOoOOo.o0oo.0O00_o.(text4, text5, this.o_o_o_._o.[text4].BaseTable.DataSet))
								{
									IL_B93:
									num2 = 152;
									flag = true;
									break;
								}
								IL_BA1:
								num2 = 154;
								if (this.Oo_.0_0O0__.(text4, text5))
								{
									IL_BB6:
									num2 = 155;
									result = true;
									goto IL_CC7;
								}
								break;
							}
							else
							{
								IL_BC3:
								num2 = 158;
								if (this.O0oo._O0..ContainsKey(text4) && this.O0oo._O0..ContainsKey(text5) && this.o.O_oO.[text4] < this.o.O_oO.[text5] && this.O0oo._O0.[text4] > this.o.O_oO.[text5])
								{
									IL_C1F:
									num2 = 159;
									MessageBox.Show("细节区之间错位！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
									IL_C38:
									num2 = 160;
									result = false;
									goto IL_CC7;
								}
								IL_C45:
								num2 = 162;
								n += -1;
							}
						}
					}
					IL_C59:
					num2 = 163;
					if (!flag)
					{
						IL_C63:
						num2 = 164;
						MessageBox.Show("子细节区必须嵌套在父表细节区之内。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						IL_C7C:
						num2 = 165;
						result = false;
						goto IL_CC7;
					}
					IL_C86:
					num2 = 166;
				}
				IL_C9B:
				num2 = 167;
				this.o.0ooOOOOoOO0..oO_o_00.0__o.(A_0);
				IL_CAD:
				num2 = 168;
				this.O.0OO0Oo..oO_o_00.0__o.(A_0);
				IL_CBF:
				num2 = 169;
				result = true;
				goto IL_CC7;
				IL_CCC:
				int num8 = num9 + 1;
				num9 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num8);
				IL_F82:
				goto IL_FB6;
				IL_F84:
				num9 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_F94:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num9 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_F84;
			}
			IL_FB6:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_FC1:
			if (num9 != 0)
			{
				ProjectData.ClearProjectError();
			}
			return result;
		}

		/// <summary>
		/// 返回或者设置工作簿的默认字体
		/// </summary>
		// Token: 0x17001208 RID: 4616
		// (get) Token: 0x060052DC RID: 21212 RVA: 0x002544C8 File Offset: 0x002526C8
		// (set) Token: 0x060052DD RID: 21213 RVA: 0x002544D5 File Offset: 0x002526D5
		public System.Drawing.Font DefaultFont
		{
			get
			{
				return this.o_o_o_._o..DefaultFont;
			}
			set
			{
				this.o_o_o_._o..DefaultFont = value;
			}
		}

		/// <summary>
		/// 返回工作表集合
		/// </summary>
		// Token: 0x17001209 RID: 4617
		// (get) Token: 0x060052DE RID: 21214 RVA: 0x002544E3 File Offset: 0x002526E3
		public SheetCollection Sheets
		{
			get
			{
				if (this.Oo_.0_0O0__. == null)
				{
					this.Oo_.0_0O0__. = new SheetCollection(this.o_o_o_._o..Sheets);
				}
				return this.Oo_.0_0O0__.;
			}
		}

		/// <summary>
		/// 加载或保存Excel文件的时候，是否保留单元格公式
		/// </summary>
		// Token: 0x1700120A RID: 4618
		// (get) Token: 0x060052DF RID: 21215 RVA: 0x00254509 File Offset: 0x00252709
		// (set) Token: 0x060052E0 RID: 21216 RVA: 0x00254516 File Offset: 0x00252716
		public bool KeepFormulas
		{
			get
			{
				return this.o_o_o_._o..KeepFormulas;
			}
			set
			{
				this.o_o_o_._o..KeepFormulas = value;
			}
		}

		/// <summary>
		/// 将工作簿保存为一个文件
		/// </summary>
		/// <param name="FileName"> 文件名称，含路径</param>
		// Token: 0x060052E1 RID: 21217 RVA: 0x00254524 File Offset: 0x00252724
		[o_00__("1151")]
		public bool Save(string FileName)
		{
			if (Operators.CompareString(c.oo0o__o00O._.().FileSystem.GetParentPath(FileName), "", true) == 0)
			{
				FileName = OO_00oOO.AttachPath + FileName;
			}
			if (!c.oo0o__o00O._.().FileSystem.DirectoryExists(c.oo0o__o00O._.().FileSystem.GetParentPath(FileName)))
			{
				c.oo0o__o00O._.().FileSystem.CreateDirectory(c.oo0o__o00O._.().FileSystem.GetParentPath(FileName));
			}
			if (c.oo0o__o00O._.().FileSystem.FileExists(FileName))
			{
				try
				{
					c.oo0o__o00O._.().FileSystem.DeleteFile(FileName);
				}
				catch (Exception ex)
				{
					MessageBox.Show("文件\"" + FileName + "\"已经被打开，请先关闭之！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					return false;
				}
			}
			if (FileName.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase))
			{
				this.o_o_o_._o..Save(FileName, FileFormat.OpenXml);
			}
			else
			{
				this.o_o_o_._o..Save(FileName, FileFormat.Biff8);
			}
			return true;
		}

		/// <summary>
		/// 创建并返回一个新的样式
		/// </summary>
		// Token: 0x060052E2 RID: 21218 RVA: 0x0025462C File Offset: 0x0025282C
		[o_00__("1146")]
		public Style NewStyle()
		{
			return new Style(new XLStyle(this.o_o_o_._o.));
		}

		// Token: 0x060052E3 RID: 21219 RVA: 0x00254640 File Offset: 0x00252840
		[MethodImpl(MethodImplOptions.NoInlining)]
		private static Assembly <<EMPTY_NAME>>()
		{
			DataRow dataRow = O00O0_oo_.O__o00o0.Ooo..Rows.Find("Foxtable");
			Assembly result;
			if (dataRow == null)
			{
				MessageBox.Show("无效配置文件！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				ProjectData.EndApp();
			}
			else
			{
				result = Ooo_.O._00o.(o__Oo__OOO0_.oo00__O0_._oO.(dataRow["Config"].ToString(), "datatable", "datarow"), "", O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()], false, "", false);
			}
			return result;
		}

		/// <summary>
		/// 保存为PDF格式
		/// </summary>
		/// <param name="fileName">文件名称，含路径</param>
		// Token: 0x060052E4 RID: 21220 RVA: 0x002546C8 File Offset: 0x002528C8
		public void SaveToPdf(string fileName)
		{
			string text = O00O0_oo_.oo___O0OO.0.() + o00O_O.oo0.0o0_0.(6) + Path.GetExtension(this.Oo_.0_0O0__.);
			this.Save(text);
			ApplicationClass applicationClass = new ApplicationClass();
			Workbook workbook = ((_Application)applicationClass).Workbooks.Open(text, RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value));
			workbook.ExportAsFixedFormat(XlFixedFormatType.xlTypePDF, fileName, RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value));
			workbook.Saved = true;
			workbook.Close(RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value));
			((_Application)applicationClass).Quit();
		}

		/// <summary>
		/// 添加后台数据表，用于打印后台数据
		/// </summary>
		/// <param name="TableName">临时表的名称，必须和报表模板中的表名保持一致</param>
		/// <param name="ConnectionName">数据源名</param>
		/// <param name="SelectString">Select语句</param>
		// Token: 0x060052E5 RID: 21221 RVA: 0x00254814 File Offset: 0x00252A14
		[o_00__("3233")]
		public void AddDataTable(string TableName, string ConnectionName, string SelectString)
		{
			this.OOOOO0O.__OOOO. = true;
			O__ o__ = new O__();
			o__.O_o0_00oOoo.o. = ConnectionName;
			o__.oo_0O0O_.0. = TableName;
			o__.O0oO._. = SelectString;
			this.O__._O000_..Add(o__);
		}

		/// <summary>
		/// 指定一个临时DataTable作为报表的数据来源
		/// </summary>
		/// <param name="TableName">临时表的名称，必须和报表模板中的表名保持一致</param>
		/// <param name="DataTable">一个临时DataTable，此DataTable不能是DataTables中的一员</param>
		// Token: 0x060052E6 RID: 21222 RVA: 0x00254850 File Offset: 0x00252A50
		[o_00__("3233")]
		public void AddDataTable(string TableName, Foxtable.DataTable DataTable)
		{
			if (DataTable.BaseTable.DataSet == null)
			{
				this.OOOOO0O.__OOOO. = true;
				O__ o__ = new O__();
				o__.oo_0O0O_.0. = TableName;
				o__.oo_0O0O_.0. = DataTable;
				this.O__._O000_..Add(o__);
				return;
			}
			OO_00oOO.PopMessage("添加表失败，此表已属于某DataSet", "提示", PopiconEnum.Infomation, -1);
		}

		/// <summary>
		/// 在通过AddDataTable增加的临时表之间创建关联
		/// </summary>
		/// <param name="ParentTable">父表</param>
		/// <param name="ParentColumn">父表关联列</param>
		/// <param name="ChildTable">子表</param>
		/// <param name="ChildColumn">子表关联列</param>
		// Token: 0x060052E7 RID: 21223 RVA: 0x002548A3 File Offset: 0x00252AA3
		[o_00__("3233")]
		public void AddRelation(string ParentTable, string ParentColumn, string ChildTable, string ChildColumn)
		{
			this.AddRelation(ParentTable, new string[]
			{
				ParentColumn
			}, ChildTable, new string[]
			{
				ChildColumn
			});
		}

		/// <summary>
		/// 在通过AddDataTable增加的临时表之间创建关联
		/// </summary>
		/// <param name="ParentTable">父表</param>
		/// <param name="ParentColumns">一个字符数组，指定多个父表关联列</param>
		/// <param name="ChildTable">子表</param>
		/// <param name="ChildColumns">一个字符数组，指定多个子表关联列</param>
		// Token: 0x060052E8 RID: 21224 RVA: 0x002548C4 File Offset: 0x00252AC4
		[o_00__("3233")]
		public void AddRelation(string ParentTable, string[] ParentColumns, string ChildTable, string[] ChildColumns)
		{
			this.OOOOO0O.__OOOO. = true;
			O0_0_00O0o00 o0_0_00O0o = new O0_0_00O0o00();
			o0_0_00O0o.Oo_Oo0O.O. = ParentTable;
			o0_0_00O0o.Oo_Oo0O.O. = ParentColumns;
			o0_0_00O0o.o0_O.00o_00o. = ChildTable;
			o0_0_00O0o.o0_O.00o_00o. = ChildColumns;
			this.O__._O000_..Add(o0_0_00O0o);
		}

		// Token: 0x060052E9 RID: 21225 RVA: 0x00254908 File Offset: 0x00252B08
		private bool <<EMPTY_NAME>>(string A_0, string A_1)
		{
			try
			{
				foreach (O0_0_00O0o00 o0_0_00O0o in this.O__._O000_.)
				{
					if (Operators.CompareString(o0_0_00O0o.Oo_Oo0O.O., A_0, true) == 0 && Operators.CompareString(o0_0_00O0o.o0_O.00o_00o., A_1, true) == 0)
					{
						return true;
					}
				}
			}
			finally
			{
				List<O0_0_00O0o00>.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
			return false;
		}

		// Token: 0x060052EA RID: 21226 RVA: 0x0025497C File Offset: 0x00252B7C
		private void <<EMPTY_NAME>>()
		{
			if (this.OOOOO0O.__OOOO.)
			{
				this.OOOOO0O.__OOOO. = false;
				try
				{
					foreach (O__ o__ in this.O__._O000_.)
					{
						if (this.o_o_o_._o. == null)
						{
							this.o_o_o_._o. = new DataSet();
							this.o_o_o_._o..EnforceConstraints = false;
						}
						if (Operators.CompareString(o__.O0oO._., "", true) > 0)
						{
							Foxtable.DataTable dataTable = new SQLCommand(o__.O0oO._., o__.O_o0_00oOoo.o.).ExecuteReader(false);
							dataTable.BaseTable.TableName = o__.oo_0O0O_.0.;
							this.o_o_o_._o..Tables.Add(dataTable.BaseTable);
							this.o_o_o_._o..add(o__.oo_0O0O_.0., dataTable);
						}
						else if (o__.oo_0O0O_.0. != null)
						{
							this.o_o_o_._o..Tables.Add(o__.oo_0O0O_.0..BaseTable);
							o__.oo_0O0O_.0..BaseTable.TableName = o__.oo_0O0O_.0.;
							this.o_o_o_._o..add(o__.oo_0O0O_.0., o__.oo_0O0O_.0.);
						}
					}
				}
				finally
				{
					List<O__>.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
				if (this.O__._O000_..Count > 0)
				{
					try
					{
						foreach (O0_0_00O0o00 o0_0_00O0o in this.O__._O000_.)
						{
							if (!this.o_o_o_._o..Tables.Contains(o0_0_00O0o.Oo_Oo0O.O..ToLower()) || !this.o_o_o_._o..Tables.Contains(o0_0_00O0o.o0_O.00o_00o.) || o0_0_00O0o.Oo_Oo0O.O..Length != o0_0_00O0o.o0_O.00o_00o..Length || o0_0_00O0o.Oo_Oo0O.O..Length == 0)
							{
								OO_00oOO.PopMessage("创建关联失败!", "提示", PopiconEnum.Infomation, -1);
								this.o_o_o_._o..Reset();
								return;
							}
							List<DataColumn> list = new List<DataColumn>();
							List<DataColumn> list2 = new List<DataColumn>();
							int num = o0_0_00O0o.Oo_Oo0O.O..Length - 1;
							for (int i = 0; i <= num; i++)
							{
								if (this.o_o_o_._o..Tables[o0_0_00O0o.Oo_Oo0O.O.].Columns[o0_0_00O0o.Oo_Oo0O.O.[i]].DataType != this.o_o_o_._o..Tables[o0_0_00O0o.o0_O.00o_00o.].Columns[o0_0_00O0o.o0_O.00o_00o.[i]].DataType)
								{
									OO_00oOO.PopMessage("关联列数据类型不匹配!", "提示", PopiconEnum.Infomation, -1);
									this.o_o_o_._o..Reset();
									return;
								}
								list.Add(this.o_o_o_._o..Tables[o0_0_00O0o.Oo_Oo0O.O.].Columns[o0_0_00O0o.Oo_Oo0O.O.[i]]);
								list2.Add(this.o_o_o_._o..Tables[o0_0_00O0o.o0_O.00o_00o.].Columns[o0_0_00O0o.o0_O.00o_00o.[i]]);
							}
							DataRelation dataRelation = new DataRelation(o0_0_00O0o.o0_O.00o_00o., list.ToArray(), list2.ToArray());
							dataRelation.RelationName = o00O_O.oo0.0o0_0.(10);
							this.o_o_o_._o..Relations.Add(dataRelation);
						}
					}
					finally
					{
						List<O0_0_00O0o00>.Enumerator enumerator2;
						((IDisposable)enumerator2).Dispose();
					}
				}
				try
				{
					foreach (Foxtable.DataTable dataTable2 in this.o_o_o_._o.._List.Values)
					{
						if (OO_00oOO.DataTables.Contains(dataTable2.BaseTable.TableName))
						{
							Foxtable.DataTable dataTable3 = OO_00oOO.DataTables[dataTable2.BaseTable.TableName];
							try
							{
								foreach (DataCol dataCol in dataTable2.DataCols)
								{
									if (dataTable3.DataCols.Contains(dataCol.Name))
									{
										dataCol.ExtendType = dataTable3.DataCols[dataCol.Name].ExtendType;
										dataCol.Remote = dataTable3.DataCols[dataCol.Name].Remote;
										if (dataCol.Remote & dataTable3.DataCols[dataCol.Name].FTPClient != null)
										{
											dataCol.FTPClient = dataTable3.DataCols[dataCol.Name].FTPClient.o_O0oo.O___0.();
										}
									}
								}
							}
							finally
							{
								IEnumerator<DataCol> enumerator4;
								if (enumerator4 != null)
								{
									enumerator4.Dispose();
								}
							}
						}
					}
				}
				finally
				{
					Dictionary<string, Foxtable.DataTable>.ValueCollection.Enumerator enumerator3;
					((IDisposable)enumerator3).Dispose();
				}
			}
		}

		// Token: 0x1700120B RID: 4619
		// (get) Token: 0x060052EB RID: 21227 RVA: 0x00254E68 File Offset: 0x00253068
		[EditorBrowsable(EditorBrowsableState.Never)]
		public tempDataTableCollection DataTables
		{
			get
			{
				if (this.OOOOO0O.__OOOO.)
				{
					this.O__0__oO.oOoo.();
				}
				return this.o_o_o_._o.;
			}
		}

		/// <summary>
		/// 保存工作簿为HTML文件
		/// </summary>
		/// <param name="fileName">文件名，含路径</param>
		// Token: 0x060052EC RID: 21228 RVA: 0x00254E80 File Offset: 0x00253080
		public void SaveToHTML(string fileName)
		{
			if (OO_00oOO.FileSys.FileExists(fileName))
			{
				OO_00oOO.FileSys.DeleteFile(fileName);
			}
			string text = O00O0_oo_.oo___O0OO.0.() + o00O_O.oo0.0o0_0.(6) + Path.GetExtension(this.Oo_.0_0O0__.);
			this.Save(text);
			ApplicationClass applicationClass = new ApplicationClass();
			Workbook workbook = ((_Application)applicationClass).Workbooks.Open(text, RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value));
			workbook.SaveAs(fileName, XlFileFormat.xlHtml, RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), XlSaveAsAccessMode.xlNoChange, RuntimeHelpers.GetObjectValue(Missing.Value), false, RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value));
			workbook.Saved = true;
			workbook.Close(RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value));
			((_Application)applicationClass).Quit();
		}

		/// <summary>
		/// 将工作簿保存为MHT文件
		/// </summary>
		/// <param name="fileName">文件名，含路径</param>
		// Token: 0x060052ED RID: 21229 RVA: 0x00254FFC File Offset: 0x002531FC
		public void SaveToMHT(string fileName)
		{
			if (OO_00oOO.FileSys.FileExists(fileName))
			{
				OO_00oOO.FileSys.DeleteFile(fileName);
			}
			string text = O00O0_oo_.oo___O0OO.0.() + o00O_O.oo0.0o0_0.(6) + Path.GetExtension(this.Oo_.0_0O0__.);
			this.Save(text);
			ApplicationClass applicationClass = new ApplicationClass();
			Workbook workbook = ((_Application)applicationClass).Workbooks.Open(text, RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value));
			workbook.SaveAs(fileName, XlFileFormat.xlWebArchive, RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), XlSaveAsAccessMode.xlNoChange, RuntimeHelpers.GetObjectValue(Missing.Value), false, RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value));
			workbook.Saved = true;
			workbook.Close(RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value));
			((_Application)applicationClass).Quit();
		}

		// Token: 0x060052EE RID: 21230 RVA: 0x00255178 File Offset: 0x00253378
		private System.Data.DataTable <<EMPTY_NAME>>(System.Data.DataTable A_0)
		{
			System.Data.DataTable dataTable = new System.Data.DataTable();
			try
			{
				foreach (object obj in A_0.Columns)
				{
					DataColumn dataColumn = (DataColumn)obj;
					DataColumn dataColumn2 = new DataColumn(dataColumn.ColumnName, dataColumn.DataType);
					dataColumn2.MaxLength = dataColumn.MaxLength;
					dataTable.Columns.Add(dataColumn2);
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
			return dataTable;
		}

		// Token: 0x0400224C RID: 8780
		internal C1XLBook <<EMPTY_NAME>>;

		// Token: 0x0400224D RID: 8781
		private int <<EMPTY_NAME>>;

		// Token: 0x0400224E RID: 8782
		private Dictionary<string, object> <<EMPTY_NAME>>;

		// Token: 0x0400224F RID: 8783
		private bool <<EMPTY_NAME>>;

		// Token: 0x04002250 RID: 8784
		private string <<EMPTY_NAME>>;

		// Token: 0x04002251 RID: 8785
		private string <<EMPTY_NAME>>;

		// Token: 0x04002252 RID: 8786
		private Foxtable.DataTable <<EMPTY_NAME>>;

		// Token: 0x04002253 RID: 8787
		private int <<EMPTY_NAME>>;

		// Token: 0x04002254 RID: 8788
		private int <<EMPTY_NAME>>;

		// Token: 0x04002255 RID: 8789
		private string <<EMPTY_NAME>>;

		// Token: 0x04002256 RID: 8790
		private List<DataRow> <<EMPTY_NAME>>;

		// Token: 0x04002257 RID: 8791
		private Dictionary<string, List<DataRow>> <<EMPTY_NAME>>;

		// Token: 0x04002258 RID: 8792
		private Book.OOoo_o000 <<EMPTY_NAME>>;

		// Token: 0x04002259 RID: 8793
		private Book.OOoo_o000 <<EMPTY_NAME>>;

		// Token: 0x0400225A RID: 8794
		private Dictionary<string, int> <<EMPTY_NAME>>;

		// Token: 0x0400225B RID: 8795
		private Dictionary<string, int> <<EMPTY_NAME>>;

		// Token: 0x0400225C RID: 8796
		private Dictionary<string, int> <<EMPTY_NAME>>;

		// Token: 0x0400225D RID: 8797
		private Dictionary<string, string> <<EMPTY_NAME>>;

		// Token: 0x0400225E RID: 8798
		private Dictionary<string, string> <<EMPTY_NAME>>;

		// Token: 0x0400225F RID: 8799
		private Dictionary<string, int> <<EMPTY_NAME>>;

		// Token: 0x04002260 RID: 8800
		private Dictionary<string, int> <<EMPTY_NAME>>;

		// Token: 0x04002261 RID: 8801
		private List<int> <<EMPTY_NAME>>;

		// Token: 0x04002262 RID: 8802
		private RichTextBox <<EMPTY_NAME>>;

		// Token: 0x04002263 RID: 8803
		internal DataSet <<EMPTY_NAME>>;

		// Token: 0x04002264 RID: 8804
		private tempDataTableCollection <<EMPTY_NAME>>;

		// Token: 0x04002265 RID: 8805
		private List<O0_0_00O0o00> <<EMPTY_NAME>>;

		// Token: 0x04002266 RID: 8806
		private List<O__> <<EMPTY_NAME>>;

		// Token: 0x04002267 RID: 8807
		private bool <<EMPTY_NAME>>;

		// Token: 0x04002268 RID: 8808
		private bool <<EMPTY_NAME>>;

		// Token: 0x04002269 RID: 8809
		private bool <<EMPTY_NAME>>;

		// Token: 0x0400226A RID: 8810
		private static Assembly <<EMPTY_NAME>>;

		// Token: 0x0400226B RID: 8811
		private static bool <<EMPTY_NAME>>;

		// Token: 0x0400226C RID: 8812
		private SheetCollection <<EMPTY_NAME>>;

		// Token: 0x020004ED RID: 1261
		internal class oo0OO0_0o0O_O
		{
			// Token: 0x060052EF RID: 21231 RVA: 0x00255200 File Offset: 0x00253400
			public oo0OO0_0o0O_O()
			{
				this.o_o_o_._o. = new List<DataRow>();
			}

			// Token: 0x0400226D RID: 8813
			internal string <<EMPTY_NAME>>;

			// Token: 0x0400226E RID: 8814
			internal string <<EMPTY_NAME>>;

			// Token: 0x0400226F RID: 8815
			internal int <<EMPTY_NAME>>;

			// Token: 0x04002270 RID: 8816
			internal int <<EMPTY_NAME>>;

			// Token: 0x04002271 RID: 8817
			internal List<DataRow> <<EMPTY_NAME>>;

			// Token: 0x04002272 RID: 8818
			internal bool <<EMPTY_NAME>>;

			// Token: 0x04002273 RID: 8819
			internal bool <<EMPTY_NAME>>;
		}

		// Token: 0x020004EE RID: 1262
		internal class OOoo_o000 : List<Book.oo0OO0_0o0O_O>
		{
			// Token: 0x060052F0 RID: 21232 RVA: 0x00255213 File Offset: 0x00253413
			public OOoo_o000()
			{
				this.oO_o_00.0__o. = new List<Book.oo0OO0_0o0O_O>();
				this.oo.OOo. = new List<Book.oo0OO0_0o0O_O>();
				this.Ooo0._. = new List<Book.oo0OO0_0o0O_O>();
				this.oO_o_00.0__o. = new tempDataTableCollection();
			}

			// Token: 0x060052F1 RID: 21233 RVA: 0x00255248 File Offset: 0x00253448
			internal Book.oo0OO0_0o0O_O <<EMPTY_NAME>>(string A_0, string A_1)
			{
				try
				{
					foreach (Book.oo0OO0_0o0O_O oo0OO0_0o0O_O in this)
					{
						if (Operators.CompareString(oo0OO0_0o0O_O.oo_O.OoO0OOoo_., A_0, true) == 0 && Operators.CompareString(oo0OO0_0o0O_O.o.O_oO., A_1, true) == 0)
						{
							return oo0OO0_0o0O_O;
						}
					}
				}
				finally
				{
					List<Book.oo0OO0_0o0O_O>.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
				return null;
			}

			// Token: 0x060052F2 RID: 21234 RVA: 0x002552B4 File Offset: 0x002534B4
			internal Book.oo0OO0_0o0O_O <<EMPTY_NAME>>(string A_0, string A_1)
			{
				Book.oo0OO0_0o0O_O oo0OO0_0o0O_O = new Book.oo0OO0_0o0O_O();
				oo0OO0_0o0O_O.oo_O.OoO0OOoo_. = A_0;
				oo0OO0_0o0O_O.o.O_oO. = A_1;
				base.Add(oo0OO0_0o0O_O);
				return oo0OO0_0o0O_O;
			}

			// Token: 0x060052F3 RID: 21235 RVA: 0x002552E0 File Offset: 0x002534E0
			internal void <<EMPTY_NAME>>(XLSheet A_0)
			{
				try
				{
					foreach (Book.oo0OO0_0o0O_O oo0OO0_0o0O_O in this)
					{
						if (oo0OO0_0o0O_O.oo_OO.Oo_0O__0. == 0)
						{
							oo0OO0_0o0O_O.oo_OO.Oo_0O__0. = oo0OO0_0o0O_O.o_o_o_._o.;
						}
						int o_o_o_._o. = oo0OO0_0o0O_O.o_o_o_._o.;
						int oo_OO.Oo_0O__0. = oo0OO0_0o0O_O.oo_OO.Oo_0O__0.;
						for (int i = o_o_o_._o.; i <= oo_OO.Oo_0O__0.; i++)
						{
							A_0[i, 0].Value = "{Skip}";
						}
					}
				}
				finally
				{
					List<Book.oo0OO0_0o0O_O>.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
			}

			// Token: 0x060052F4 RID: 21236 RVA: 0x00255368 File Offset: 0x00253568
			internal void <<EMPTY_NAME>>(int A_0, int A_1, List<DataRow> A_2)
			{
				this.oO_o_00.0__o..Clear();
				DataRow dataRow = A_2[A_0];
				try
				{
					foreach (Book.oo0OO0_0o0O_O oo0OO0_0o0O_O in this)
					{
						if (Operators.CompareString(oo0OO0_0o0O_O.oo_O.OoO0OOoo_., dataRow.Table.TableName, true) == 0)
						{
							if (oo0OO0_0o0O_O.o_o_o_._o..Count == 0)
							{
								this.oo_O.OoO0OOoo_.(oo0OO0_0o0O_O, A_0, A_1, A_2);
								this.oO_o_00.0__o..Add(oo0OO0_0o0O_O);
							}
							else if (Operators.CompareString(oo0OO0_0o0O_O.o_o_o_._o.[oo0OO0_0o0O_O.o_o_o_._o..Count - 1][oo0OO0_0o0O_O.o.O_oO.].ToString(), dataRow[oo0OO0_0o0O_O.o.O_oO.].ToString(), true) != 0)
							{
								oo0OO0_0o0O_O.o_o_o_._o..Clear();
								this.oo_O.OoO0OOoo_.(oo0OO0_0o0O_O, A_0, A_1, A_2);
								this.oO_o_00.0__o..Add(oo0OO0_0o0O_O);
							}
							else
							{
								this.oo_O.OoO0OOoo_.(oo0OO0_0o0O_O, A_0, A_1, A_2);
							}
						}
					}
				}
				finally
				{
					List<Book.oo0OO0_0o0O_O>.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
			}

			// Token: 0x060052F5 RID: 21237 RVA: 0x00255478 File Offset: 0x00253678
			private void <<EMPTY_NAME>>(Book.oo0OO0_0o0O_O A_0, int A_1, int A_2, List<DataRow> A_3)
			{
				A_0.o_o_o_._o..Add(A_3[A_1]);
				int num = A_1 + 1;
				int num2 = Math.Min(A_1 + A_2 - 1, A_3.Count - 1);
				int num3 = num;
				while (num3 <= num2 && Operators.CompareString(A_3[A_1][A_0.o.O_oO.].ToString(), A_3[num3][A_0.o.O_oO.].ToString(), true) == 0)
				{
					A_0.o_o_o_._o..Add(A_3[num3]);
					num3++;
				}
			}

			// Token: 0x060052F6 RID: 21238 RVA: 0x00255508 File Offset: 0x00253708
			internal bool <<EMPTY_NAME>>(DataRow A_0, DataRow A_1)
			{
				try
				{
					foreach (Book.oo0OO0_0o0O_O oo0OO0_0o0O_O in this)
					{
						if (Operators.CompareString(oo0OO0_0o0O_O.oo_O.OoO0OOoo_., A_0.Table.TableName, true) == 0 && Operators.CompareString(A_0[oo0OO0_0o0O_O.o.O_oO.].ToString(), A_1[oo0OO0_0o0O_O.o.O_oO.].ToString(), true) != 0)
						{
							return false;
						}
					}
				}
				finally
				{
					List<Book.oo0OO0_0o0O_O>.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
				return true;
			}

			// Token: 0x060052F7 RID: 21239 RVA: 0x0025559C File Offset: 0x0025379C
			internal void <<EMPTY_NAME>>(int A_0, int A_1, List<DataRow> A_2)
			{
				this.Ooo0._..Clear();
				if (A_0 != A_2.Count - 1)
				{
					try
					{
						foreach (Book.oo0OO0_0o0O_O oo0OO0_0o0O_O in this)
						{
							if (oo0OO0_0o0O_O.oo_OO.Oo_0O__0. && (this.oO_o_00.0__o..Contains(oo0OO0_0o0O_O.oo_O.OoO0OOoo_.) || (OO_00oOO.Tables.get_Contains(oo0OO0_0o0O_O.oo_O.OoO0OOoo_.) && Operators.CompareString(OO_00oOO.Tables[oo0OO0_0o0O_O.oo_O.OoO0OOoo_.].DataTable.BaseTable.TableName, A_2[A_0].Table.TableName, true) == 0) || Operators.CompareString(oo0OO0_0o0O_O.oo_O.OoO0OOoo_., A_2[A_0].Table.TableName, true) == 0))
							{
								int num = A_0;
								if (A_1 > 1)
								{
									int num2 = A_0 + 1;
									int num3 = Math.Min(A_0 + A_1 - 1, A_2.Count - 1);
									int num4 = num3;
									for (int i = num2; i <= num4; i++)
									{
										if (this.oO_o_00.0__o.(A_2[i - 1], A_2[i]))
										{
											oo0OO0_0o0O_O.o_o_o_._o..Add(A_2[i - 1]);
											num = i;
										}
									}
								}
								if (num == A_2.Count - 1)
								{
									break;
								}
								DataRow dataRow = A_2[num];
								if (Operators.CompareString(A_2[num + 1][oo0OO0_0o0O_O.o.O_oO.].ToString(), dataRow[oo0OO0_0o0O_O.o.O_oO.].ToString(), true) == 0)
								{
									this.Ooo0._..Add(oo0OO0_0o0O_O);
								}
							}
						}
					}
					finally
					{
						List<Book.oo0OO0_0o0O_O>.Enumerator enumerator;
						((IDisposable)enumerator).Dispose();
					}
				}
			}

			// Token: 0x060052F8 RID: 21240 RVA: 0x00255750 File Offset: 0x00253950
			internal void <<EMPTY_NAME>>(int A_0, int A_1, List<DataRow> A_2)
			{
				this.oo.OOo..Clear();
				this.oO_o_00.0__o. = false;
				if (A_0 == A_2.Count - 1)
				{
					try
					{
						foreach (Book.oo0OO0_0o0O_O oo0OO0_0o0O_O in this)
						{
							if ((OO_00oOO.Tables.get_Contains(oo0OO0_0o0O_O.oo_O.OoO0OOoo_.) && Operators.CompareString(OO_00oOO.Tables[oo0OO0_0o0O_O.oo_O.OoO0OOoo_.].DataTable.BaseTable.TableName, A_2[A_0].Table.TableName, true) == 0) || Operators.CompareString(oo0OO0_0o0O_O.oo_O.OoO0OOoo_., A_2[A_0].Table.TableName, true) == 0)
							{
								oo0OO0_0o0O_O.o_o_o_._o..Add(A_2[A_0]);
								if (oo0OO0_0o0O_O.o_o_o_._o.)
								{
									this.oO_o_00.0__o. = true;
								}
								this.oo.OOo..Add(oo0OO0_0o0O_O);
							}
						}
						return;
					}
					finally
					{
						List<Book.oo0OO0_0o0O_O>.Enumerator enumerator;
						((IDisposable)enumerator).Dispose();
					}
				}
				int num = base.Count - 1;
				for (int i = 0; i <= num; i++)
				{
					Book.oo0OO0_0o0O_O oo0OO0_0o0O_O2 = base[i];
					if ((OO_00oOO.Tables.get_Contains(oo0OO0_0o0O_O2.oo_O.OoO0OOoo_.) && Operators.CompareString(OO_00oOO.Tables[oo0OO0_0o0O_O2.oo_O.OoO0OOoo_.].DataTable.BaseTable.TableName, A_2[A_0].Table.TableName, true) == 0) || Operators.CompareString(oo0OO0_0o0O_O2.oo_O.OoO0OOoo_., A_2[A_0].Table.TableName, true) == 0)
					{
						int num2 = A_0;
						oo0OO0_0o0O_O2.o_o_o_._o..Add(A_2[num2]);
						if (A_1 > 1)
						{
							int num3 = A_0 + 1;
							int num4 = Math.Min(A_0 + A_1 - 1, A_2.Count - 1);
							int num5 = num4;
							for (int j = num3; j <= num5; j++)
							{
								if (this.oO_o_00.0__o.(A_2[j], A_2[A_0]))
								{
									oo0OO0_0o0O_O2.o_o_o_._o..Add(A_2[j]);
									num2 = j;
								}
							}
						}
						if (num2 == A_2.Count - 1)
						{
							if (oo0OO0_0o0O_O2.o_o_o_._o.)
							{
								this.oO_o_00.0__o. = true;
							}
							this.oo.OOo..Add(oo0OO0_0o0O_O2);
						}
						else
						{
							DataRow dataRow = A_2[num2];
							DataRow dataRow2 = A_2[num2 + 1];
							int num6 = i;
							int num7 = base.Count - 1;
							int k = num6;
							while (k <= num7)
							{
								if (Operators.CompareString(dataRow2[base[k].o.O_oO.].ToString(), dataRow[base[k].o.O_oO.].ToString(), true) != 0)
								{
									this.oo.OOo..Add(oo0OO0_0o0O_O2);
									if (oo0OO0_0o0O_O2.o_o_o_._o.)
									{
										this.oO_o_00.0__o. = true;
										break;
									}
									break;
								}
								else
								{
									k++;
								}
							}
						}
					}
				}
			}

			// Token: 0x060052F9 RID: 21241 RVA: 0x00255A18 File Offset: 0x00253C18
			internal void <<EMPTY_NAME>>()
			{
				try
				{
					foreach (Book.oo0OO0_0o0O_O oo0OO0_0o0O_O in this.oo.OOo.)
					{
						oo0OO0_0o0O_O.o_o_o_._o..Clear();
					}
				}
				finally
				{
					List<Book.oo0OO0_0o0O_O>.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
				this.oo.OOo..Clear();
			}

			// Token: 0x04002274 RID: 8820
			internal List<Book.oo0OO0_0o0O_O> <<EMPTY_NAME>>;

			// Token: 0x04002275 RID: 8821
			internal List<Book.oo0OO0_0o0O_O> <<EMPTY_NAME>>;

			// Token: 0x04002276 RID: 8822
			internal List<Book.oo0OO0_0o0O_O> <<EMPTY_NAME>>;

			// Token: 0x04002277 RID: 8823
			internal bool <<EMPTY_NAME>>;

			// Token: 0x04002278 RID: 8824
			internal tempDataTableCollection <<EMPTY_NAME>>;
		}
	}
}
