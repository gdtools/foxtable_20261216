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
		// Token: 0x0600037F RID: 895 RVA: 0x0000BA64 File Offset: 0x00009C64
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
				Oo0000O_oO0.ooO_oO___O.OOO. = Ooo_.O._00o.(o__Oo__OOO0_.oo00__O0_._oO.(SysInfo.SourceString10, oo0_0OO00O.b("爵\ud8a0", a_), oo0_0OO00O.b("爵\ud8a0", a_)), "", O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()], false, "", false);
				Oo0000O_oO0.ooO_oO___O.OOO. = Oo0000O_oO0.ooO_oO___O.OOO..GetType(oo0_0OO00O.b("좜쒠톢좦춨캪", a_)).GetMethod(oo0_0OO00O.b("\uda9c爵햠쒤햦좨\ud8aa", a_));
				this.OO0_.00o.();
			}
		}

		// Token: 0x06000380 RID: 896 RVA: 0x0000BB86 File Offset: 0x00009D86
		public object <<EMPTY_NAME>>()
		{
			return this.ooO_oO___O.OOO.;
		}

		// Token: 0x06000381 RID: 897 RVA: 0x0000BB8E File Offset: 0x00009D8E
		public AttributeCollection <<EMPTY_NAME>>()
		{
			return TypeDescriptor.GetAttributes(RuntimeHelpers.GetObjectValue(this.ooO_oO___O.OOO.), true);
		}

		// Token: 0x06000382 RID: 898 RVA: 0x0000BBA1 File Offset: 0x00009DA1
		public string <<EMPTY_NAME>>()
		{
			return TypeDescriptor.GetClassName(RuntimeHelpers.GetObjectValue(this.ooO_oO___O.OOO.), true);
		}

		// Token: 0x06000383 RID: 899 RVA: 0x0000BBB4 File Offset: 0x00009DB4
		public string <<EMPTY_NAME>>()
		{
			return TypeDescriptor.GetComponentName(RuntimeHelpers.GetObjectValue(this.ooO_oO___O.OOO.), true);
		}

		// Token: 0x06000384 RID: 900 RVA: 0x0000BBC7 File Offset: 0x00009DC7
		public TypeConverter <<EMPTY_NAME>>()
		{
			return TypeDescriptor.GetConverter(this, true);
		}

		// Token: 0x06000385 RID: 901 RVA: 0x0000BBD0 File Offset: 0x00009DD0
		public EventDescriptor <<EMPTY_NAME>>()
		{
			return TypeDescriptor.GetDefaultEvent(RuntimeHelpers.GetObjectValue(this.ooO_oO___O.OOO.), true);
		}

		// Token: 0x06000386 RID: 902 RVA: 0x0000BBE3 File Offset: 0x00009DE3
		public PropertyDescriptor <<EMPTY_NAME>>()
		{
			return TypeDescriptor.GetDefaultProperty(RuntimeHelpers.GetObjectValue(this.ooO_oO___O.OOO.), true);
		}

		// Token: 0x06000387 RID: 903 RVA: 0x0000BBF6 File Offset: 0x00009DF6
		public object <<EMPTY_NAME>>(Type A_0)
		{
			return TypeDescriptor.GetEditor(RuntimeHelpers.GetObjectValue(this.ooO_oO___O.OOO.), A_0, true);
		}

		// Token: 0x06000388 RID: 904 RVA: 0x0000BC0A File Offset: 0x00009E0A
		public EventDescriptorCollection <<EMPTY_NAME>>()
		{
			return TypeDescriptor.GetEvents(RuntimeHelpers.GetObjectValue(this.ooO_oO___O.OOO.), true);
		}

		// Token: 0x06000389 RID: 905 RVA: 0x0000BC1D File Offset: 0x00009E1D
		public EventDescriptorCollection <<EMPTY_NAME>>(Attribute[] A_0)
		{
			return TypeDescriptor.GetEvents(RuntimeHelpers.GetObjectValue(this.ooO_oO___O.OOO.), A_0, true);
		}

		// Token: 0x0600038A RID: 906 RVA: 0x0000BC31 File Offset: 0x00009E31
		public PropertyDescriptorCollection <<EMPTY_NAME>>()
		{
			return this.OO0_.00o.(null);
		}

		// Token: 0x0600038B RID: 907 RVA: 0x0000BC3C File Offset: 0x00009E3C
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

		// Token: 0x0600038C RID: 908 RVA: 0x0000BCF4 File Offset: 0x00009EF4
		public object <<EMPTY_NAME>>(PropertyDescriptor A_0)
		{
			return this.ooO_oO___O.OOO.;
		}

		// Token: 0x0600038D RID: 909 RVA: 0x0000BCFC File Offset: 0x00009EFC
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

		// Token: 0x0600038E RID: 910 RVA: 0x0000BD88 File Offset: 0x00009F88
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
				List<string> list = new List<string>();
				IL_190:
				num2 = 24;
				list.Add("");
				IL_19F:
				num2 = 25;
				Dictionary<string, OleDbConnection>.KeyCollection.Enumerator enumerator2 = O00O0_oo_.O.o0o_.().Keys.GetEnumerator();
				while (enumerator2.MoveNext())
				{
					string item = enumerator2.Current;
					IL_1BE:
					num2 = 26;
					list.Add(item);
					IL_1CA:
					num2 = 27;
				}
				IL_1D6:
				num2 = 28;
				((IDisposable)enumerator2).Dispose();
				IL_1E6:
				num2 = 29;
				TypeConverter.StandardValuesCollection standardValuesCollection = new TypeConverter.StandardValuesCollection(list);
				IL_1F2:
				num2 = 30;
				result = (standardValuesCollection.Count > 0);
				IL_200:
				goto IL_2CE;
				IL_205:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_28F:
				goto IL_2C3;
				IL_291:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_2A1:;
			}
			catch when (endfilter(obj2 is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj3;
				goto IL_291;
			}
			IL_2C3:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_2CE:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
			return result;
		}

		// Token: 0x040000AF RID: 175
		private PropertyDescriptorCollection <<EMPTY_NAME>>;

		// Token: 0x040000B0 RID: 176
		private object <<EMPTY_NAME>>;

		// Token: 0x040000B1 RID: 177
		private string[] <<EMPTY_NAME>>;

		// Token: 0x040000B2 RID: 178
		private bool <<EMPTY_NAME>>;

		// Token: 0x040000B3 RID: 179
		private bool <<EMPTY_NAME>>;

		// Token: 0x040000B4 RID: 180
		private static Assembly <<EMPTY_NAME>>;

		// Token: 0x040000B5 RID: 181
		private static MethodInfo <<EMPTY_NAME>>;

		// Token: 0x040000B6 RID: 182
		private static bool <<EMPTY_NAME>>;

		// Token: 0x040000B7 RID: 183
		private string <<EMPTY_NAME>>;

		// Token: 0x040000B8 RID: 184
		private string <<EMPTY_NAME>>;

		// Token: 0x040000B9 RID: 185
		private string <<EMPTY_NAME>>;

		// Token: 0x040000BA RID: 186
		private string <<EMPTY_NAME>>;

		// Token: 0x040000BB RID: 187
		private object[] <<EMPTY_NAME>>;
	}
}
