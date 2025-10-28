using System;
using System.Data;
using Microsoft.VisualBasic;
using MySql.Data.MySqlClient;

namespace BeeTool
{
	// Token: 0x0200000C RID: 12
	public class acesso_bd_local
	{
		// Token: 0x060000E5 RID: 229 RVA: 0x00008AC0 File Offset: 0x00006CC0
		public static DataSet obter_dados(string txtselect, string tabela)
		{
			DataSet ds = new DataSet();
			MySqlConnection cnn = new MySqlConnection(acesso_bd_local.connectionString);
			try
			{
				cnn.Open();
				MySqlDataAdapter dscmd = new MySqlDataAdapter(txtselect, cnn);
				try
				{
					dscmd.Fill(ds, tabela);
				}
				catch (Exception ex)
				{
					Interaction.MsgBox("Base de Dados inacessivél!", MsgBoxStyle.Critical, "Erro de Conexão");
				}
				cnn.Close();
			}
			catch (Exception ex2)
			{
				Interaction.MsgBox("Servidor inatingível!", MsgBoxStyle.Critical, "Erro de Conexão");
			}
			return ds;
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00008B6C File Offset: 0x00006D6C
		public static DataSet obter_dados_ocs(string txtselect, string tabela)
		{
			DataSet ds = new DataSet();
			MySqlConnection cnn = new MySqlConnection(acesso_bd_local.connectionString_ocs);
			try
			{
				cnn.Open();
				MySqlDataAdapter dscmd = new MySqlDataAdapter(txtselect, cnn);
				try
				{
					dscmd.Fill(ds, tabela);
				}
				catch (Exception ex)
				{
					Interaction.MsgBox("Base de Dados OCS inacessivél!", MsgBoxStyle.Critical, "Erro de Conexão");
				}
				cnn.Close();
			}
			catch (Exception ex2)
			{
				Interaction.MsgBox("Servidor OCS inatingível!", MsgBoxStyle.Critical, "Erro de Conexão");
			}
			return ds;
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x00008C18 File Offset: 0x00006E18
		public static bool inserir_dados(string txtselect, string tabela)
		{
			DataSet ds = new DataSet();
			bool temp = true;
			MySqlConnection cnn = new MySqlConnection(acesso_bd_local.connectionString);
			try
			{
				cnn.Open();
				MySqlDataAdapter dscmd = new MySqlDataAdapter(txtselect, cnn);
				try
				{
					dscmd.Fill(ds, tabela);
					Interaction.MsgBox("Inserido com sucesso!!!", MsgBoxStyle.OkOnly, null);
				}
				catch (Exception ex)
				{
					Interaction.MsgBox("Base de Dados inacessivél!", MsgBoxStyle.Critical, "Erro de Conexão");
					temp = false;
				}
				cnn.Close();
			}
			catch (Exception ex2)
			{
				Interaction.MsgBox("Servidor inatingível!", MsgBoxStyle.Critical, "Erro de Conexão");
				temp = false;
			}
			return temp;
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x00008CD8 File Offset: 0x00006ED8
		public static bool inserir_logs(string txtselect, string tabela)
		{
			DataSet ds = new DataSet();
			bool temp = true;
			MySqlConnection cnn = new MySqlConnection(acesso_bd_local.connectionString);
			try
			{
				cnn.Open();
				MySqlDataAdapter dscmd = new MySqlDataAdapter(txtselect, cnn);
				try
				{
					dscmd.Fill(ds, tabela);
				}
				catch (Exception ex)
				{
					Interaction.MsgBox("Base de Dados inacessivél!", MsgBoxStyle.Critical, "Erro de Conexão");
					temp = false;
				}
				cnn.Close();
			}
			catch (Exception ex2)
			{
				Interaction.MsgBox("Servidor inatingível!", MsgBoxStyle.Critical, "Erro de Conexão");
				temp = false;
			}
			return temp;
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x00008D8C File Offset: 0x00006F8C
		public static bool update_dados(string txtselect, string tabela)
		{
			DataSet ds = new DataSet();
			bool temp = true;
			MySqlConnection cnn = new MySqlConnection(acesso_bd_local.connectionString);
			try
			{
				cnn.Open();
				MySqlDataAdapter dscmd = new MySqlDataAdapter(txtselect, cnn);
				try
				{
					dscmd.Fill(ds, tabela);
					Interaction.MsgBox("Removidas com sucesso!!!", MsgBoxStyle.OkOnly, null);
				}
				catch (Exception ex)
				{
					Interaction.MsgBox("Base de Dados inacessivél!", MsgBoxStyle.Critical, "Erro de Conexão");
					temp = false;
				}
				cnn.Close();
			}
			catch (Exception ex2)
			{
				Interaction.MsgBox("Servidor inatingível!", MsgBoxStyle.Critical, "Erro de Conexão");
				temp = false;
			}
			return temp;
		}

		// Token: 0x0400003A RID: 58
		private static string connectionString = "server=172.16.43.90;User Id=beetool;password=sip32;Persist Security Info=True;database=sav_util";

		// Token: 0x0400003B RID: 59
		private static string connectionString_ocs = "server=172.16.43.20;User Id=beetool;password=sip32;Persist Security Info=True;database=ocsweb";
	}
}
