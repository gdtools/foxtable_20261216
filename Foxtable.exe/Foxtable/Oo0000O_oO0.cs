using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.OleDb;
using System.Reflection;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000067 RID: 103
	[TypeConverter(typeof(oOo0OO_oO))]
	internal class Oo0000O_oO0 : ICustomTypeDescriptor
	{
		// Token: 0x0600038F RID: 911 RVA: 0x0000D890 File Offset: 0x0000BA90
		public Oo0000O_oO0(object A_0, string[] A_1, bool A_2, bool A_3)
		{
			int a_ = 14;
			base..ctor();
			this.ooO.0__O0o__00. = "";
			this.oO_00O.o0_. = "";
			this.Oo.o0o0O_O. = "";
			this.o00_Oo0_.o. = "";
			this.ooO_oO___O.OOO. = new object[]
			{
				this.Oo.o0o0O_O.,
				this.o00_Oo0_.o.,
				this.ooO.0__O0o__00.
			};
			this.ooO_oO___O.OOO. = RuntimeHelpers.GetObjectValue(A_0);
			this.ooO_oO___O.OOO. = A_1;
			this.ooO.0__O0o__00. = A_2;
			this.O_00_oo__OO.o. = A_3;
			if (Oo0000O_oO0.ooO_oO___O.OOO. == null)
			{
				Oo0000O_oO0.ooO_oO___O.OOO. = Ooo_.O._00o.(o__Oo__OOO0_.oo00__O0_._oO.(SysInfo.SourceString10, oo0_0OO00O.b("솩즫힭", a_), oo0_0OO00O.b("솩즫힭", a_)), "", O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()], false, "", false);
				Oo0000O_oO0.ooO_oO___O.OOO. = Oo0000O_oO0.ooO_oO___O.OOO..GetType(oo0_0OO00O.b("ﾩ\udfab쮭슯\udbb3튵\uddb7", a_)).GetMethod(oo0_0OO00O.b("즫\udaad펱욳ힵ쮷", a_));
				this.OO0_.00o.();
			}
		}

		// Token: 0x06000390 RID: 912 RVA: 0x0000D9B2 File Offset: 0x0000BBB2
		public object <<EMPTY_NAME>>()
		{
			return this.ooO_oO___O.OOO.;
		}

		// Token: 0x06000391 RID: 913 RVA: 0x0000D9BA File Offset: 0x0000BBBA
		public AttributeCollection <<EMPTY_NAME>>()
		{
			return TypeDescriptor.GetAttributes(RuntimeHelpers.GetObjectValue(this.ooO_oO___O.OOO.), true);
		}

		// Token: 0x06000392 RID: 914 RVA: 0x0000D9CD File Offset: 0x0000BBCD
		public string <<EMPTY_NAME>>()
		{
			return TypeDescriptor.GetClassName(RuntimeHelpers.GetObjectValue(this.ooO_oO___O.OOO.), true);
		}

		// Token: 0x06000393 RID: 915 RVA: 0x0000D9E0 File Offset: 0x0000BBE0
		public string <<EMPTY_NAME>>()
		{
			return TypeDescriptor.GetComponentName(RuntimeHelpers.GetObjectValue(this.ooO_oO___O.OOO.), true);
		}

		// Token: 0x06000394 RID: 916 RVA: 0x0000D9F3 File Offset: 0x0000BBF3
		public TypeConverter <<EMPTY_NAME>>()
		{
			return TypeDescriptor.GetConverter(this, true);
		}

		// Token: 0x06000395 RID: 917 RVA: 0x0000D9FC File Offset: 0x0000BBFC
		public EventDescriptor <<EMPTY_NAME>>()
		{
			return TypeDescriptor.GetDefaultEvent(RuntimeHelpers.GetObjectValue(this.ooO_oO___O.OOO.), true);
		}

		// Token: 0x06000396 RID: 918 RVA: 0x0000DA0F File Offset: 0x0000BC0F
		public PropertyDescriptor <<EMPTY_NAME>>()
		{
			return TypeDescriptor.GetDefaultProperty(RuntimeHelpers.GetObjectValue(this.ooO_oO___O.OOO.), true);
		}

		// Token: 0x06000397 RID: 919 RVA: 0x0000DA22 File Offset: 0x0000BC22
		public object <<EMPTY_NAME>>(Type A_0)
		{
			return TypeDescriptor.GetEditor(RuntimeHelpers.GetObjectValue(this.ooO_oO___O.OOO.), A_0, true);
		}

		// Token: 0x06000398 RID: 920 RVA: 0x0000DA36 File Offset: 0x0000BC36
		public EventDescriptorCollection <<EMPTY_NAME>>()
		{
			return TypeDescriptor.GetEvents(RuntimeHelpers.GetObjectValue(this.ooO_oO___O.OOO.), true);
		}

		// Token: 0x06000399 RID: 921 RVA: 0x0000DA49 File Offset: 0x0000BC49
		public EventDescriptorCollection <<EMPTY_NAME>>(Attribute[] A_0)
		{
			return TypeDescriptor.GetEvents(RuntimeHelpers.GetObjectValue(this.ooO_oO___O.OOO.), A_0, true);
		}

		// Token: 0x0600039A RID: 922 RVA: 0x0000DA5D File Offset: 0x0000BC5D
		public PropertyDescriptorCollection <<EMPTY_NAME>>()
		{
			return this.OO0_.00o.(null);
		}

		// Token: 0x0600039B RID: 923 RVA: 0x0000DA68 File Offset: 0x0000BC68
		public PropertyDescriptorCollection <<EMPTY_NAME>>(Attribute[] A_0)
		{
			if (this.ooO_oO___O.OOO. == null)
			{
				PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(RuntimeHelpers.GetObjectValue(this.ooO_oO___O.OOO.), A_0, true);
				this.ooO_oO___O.OOO. = new PropertyDescriptorCollection(null);
				try
				{
					foreach (object obj in properties)
					{
						PropertyDescriptor propertyDescriptor = (PropertyDescriptor)obj;
						if (O0_0_O__.oO.oO_o__.(RuntimeHelpers.GetObjectValue(this.ooO_oO___O.OOO.), propertyDescriptor) && !(oo0_0OO00O.o0___00_oo_.o.(propertyDescriptor) ^ this.O_00_oo__OO.o.) && this.ooO_oO___O.OOO.(propertyDescriptor))
						{
							this.ooO_oO___O.OOO..Add(propertyDescriptor);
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
			return this.ooO_oO___O.OOO.;
		}

		// Token: 0x0600039C RID: 924 RVA: 0x0000DB20 File Offset: 0x0000BD20
		public object <<EMPTY_NAME>>(PropertyDescriptor A_0)
		{
			return this.ooO_oO___O.OOO.;
		}

		// Token: 0x0600039D RID: 925 RVA: 0x0000DB28 File Offset: 0x0000BD28
		private bool <<EMPTY_NAME>>(PropertyDescriptor A_0)
		{
			bool result;
			if (this.ooO_oO___O.OOO..Length < 1)
			{
				result = true;
			}
			else
			{
				Attribute attribute = A_0.Attributes[typeof(CategoryAttribute)];
				if (attribute == null)
				{
					if (!this.ooO.0__O0o__00.)
					{
						result = true;
					}
				}
				else if (this.ooO.0__O0o__00. && Array.IndexOf<string>(this.ooO_oO___O.OOO., ((CategoryAttribute)attribute).Category) >= 0)
				{
					result = true;
				}
				else if (!this.ooO.0__O0o__00. && Array.IndexOf<string>(this.ooO_oO___O.OOO., ((CategoryAttribute)attribute).Category) < 0)
				{
					result = true;
				}
			}
			return result;
		}

		// Token: 0x0600039E RID: 926 RVA: 0x0000DBB4 File Offset: 0x0000BDB4
		private bool <<EMPTY_NAME>>()
		{
			int num;
			bool result;
			int num4;
			object obj2;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				PropertyDescriptorCollection propertyDescriptorCollection = null;
				IL_0C:
				num2 = 3;
				Attribute[] attributes = new Attribute[0];
				IL_16:
				num2 = 4;
				if (propertyDescriptorCollection != null)
				{
					goto IL_119;
				}
				IL_1F:
				num2 = 5;
				PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(RuntimeHelpers.GetObjectValue(this.ooO_oO___O.OOO.), attributes, true);
				IL_36:
				num2 = 6;
				propertyDescriptorCollection = new PropertyDescriptorCollection(null);
				IL_40:
				num2 = 7;
				Oo0000O_oO0.ooO_oO___O.OOO..Invoke(null, this.ooO_oO___O.OOO.);
				IL_54:
				num2 = 8;
				this.Oo.o0o0O_O. = this.ooO_oO___O.OOO.[0].ToString();
				IL_69:
				num2 = 9;
				this.o00_Oo0_.o. = this.ooO_oO___O.OOO.[1].ToString();
				IL_7F:
				num2 = 10;
				this.ooO.0__O0o__00. = this.ooO_oO___O.OOO.[2].ToString();
				IL_95:
				num2 = 11;
				IEnumerator enumerator = properties.GetEnumerator();
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					PropertyDescriptor propertyDescriptor = (PropertyDescriptor)obj;
					IL_B1:
					num2 = 12;
					if (O0_0_O__.oO.oO_o__.(RuntimeHelpers.GetObjectValue(this.ooO_oO___O.OOO.), propertyDescriptor))
					{
						IL_C8:
						num2 = 14;
						if (!(oo0_0OO00O.o0___00_oo_.o.(propertyDescriptor) ^ this.O_00_oo__OO.o.))
						{
							IL_DB:
							num2 = 15;
							if (this.ooO_oO___O.OOO.(propertyDescriptor))
							{
								IL_E8:
								num2 = 16;
								propertyDescriptorCollection.Add(propertyDescriptor);
							}
						}
					}
					IL_F5:
					num2 = 17;
				}
				IL_101:
				num2 = 18;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
				IL_119:
				num2 = 19;
				if (Operators.CompareString(this.ooO.0__O0o__00., "", true) <= 0)
				{
					goto IL_150;
				}
				IL_130:
				num2 = 20;
				this.ooO.0__O0o__00. = o__Oo__OOO0_.oo00__O0_._oO.(this.ooO.0__O0o__00., this.Oo.o0o0O_O., this.o00_Oo0_.o.);
				IL_150:
				num2 = 21;
				this.oO_00O.o0_. = this.Oo.o0o0O_O. + this.o00_Oo0_.o.;
				IL_16A:
				num2 = 22;
				this.oO_00O.o0_. = o__Oo__OOO0_.MD5Encrypt(this.oO_00O.o0_.).Substring(0, 16);
				IL_186:
				num2 = 23;
				O00O0_oo_.O__o00o0.Ooo..PropertyIsValid = (Operators.CompareString(this.ooO.0__O0o__00., this.oO_00O.o0_., true) == 0);
				IL_1A8:
				num2 = 24;
				List<string> list = new List<string>();
				IL_1B2:
				num2 = 25;
				list.Add("");
				IL_1C1:
				num2 = 26;
				Dictionary<string, OleDbConnection>.KeyCollection.Enumerator enumerator2 = O00O0_oo_.O.o0o_.().Keys.GetEnumerator();
				while (enumerator2.MoveNext())
				{
					string item = enumerator2.Current;
					IL_1E0:
					num2 = 27;
					list.Add(item);
					IL_1EC:
					num2 = 28;
				}
				IL_1F8:
				num2 = 29;
				((IDisposable)enumerator2).Dispose();
				IL_208:
				num2 = 30;
				TypeConverter.StandardValuesCollection standardValuesCollection = new TypeConverter.StandardValuesCollection(list);
				IL_214:
				num2 = 31;
				result = (standardValuesCollection.Count > 0);
				IL_222:
				goto IL_2F4;
				IL_227:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_2B5:
				goto IL_2E9;
				IL_2B7:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_2C7:;
			}
			catch when (endfilter(obj2 is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj3;
				goto IL_2B7;
			}
			IL_2E9:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_2F4:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
			return result;
		}

		// Token: 0x040000BF RID: 191
		private PropertyDescriptorCollection <<EMPTY_NAME>>;

		// Token: 0x040000C0 RID: 192
		private object <<EMPTY_NAME>>;

		// Token: 0x040000C1 RID: 193
		private string[] <<EMPTY_NAME>>;

		// Token: 0x040000C2 RID: 194
		private bool <<EMPTY_NAME>>;

		// Token: 0x040000C3 RID: 195
		private bool <<EMPTY_NAME>>;

		// Token: 0x040000C4 RID: 196
		private static Assembly <<EMPTY_NAME>>;

		// Token: 0x040000C5 RID: 197
		private static MethodInfo <<EMPTY_NAME>>;

		// Token: 0x040000C6 RID: 198
		private static bool <<EMPTY_NAME>>;

		// Token: 0x040000C7 RID: 199
		private string <<EMPTY_NAME>>;

		// Token: 0x040000C8 RID: 200
		private string <<EMPTY_NAME>>;

		// Token: 0x040000C9 RID: 201
		private string <<EMPTY_NAME>>;

		// Token: 0x040000CA RID: 202
		private string <<EMPTY_NAME>>;

		// Token: 0x040000CB RID: 203
		private object[] <<EMPTY_NAME>>;
	}
}
