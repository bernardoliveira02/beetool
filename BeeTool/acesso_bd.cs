using System;
using System.Data;
using Microsoft.VisualBasic;
using MySql.Data.MySqlClient;

namespace BeeTool
{
	// Token: 0x02000008 RID: 8
	public class acesso_bd
	{
		// Token: 0x06000045 RID: 69 RVA: 0x00002CA8 File Offset: 0x00000EA8
		public static DataSet obter_dados(string txtselect, string tabela)
		{
			DataSet ds = new DataSet();
			MySqlConnection cnn = new MySqlConnection(acesso_bd.connectionString);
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

		// Token: 0x06000046 RID: 70 RVA: 0x00002D54 File Offset: 0x00000F54
		public static DataSet obter_dados_ocs(string txtselect, string tabela)
		{
			DataSet ds = new DataSet();
			MySqlConnection cnn = new MySqlConnection(acesso_bd.connectionString_ocs);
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

		// Token: 0x06000047 RID: 71 RVA: 0x00002E00 File Offset: 0x00001000
		public static bool inserir_dados(string txtselect, string tabela)
		{
			DataSet ds = new DataSet();
			bool temp = true;
			MySqlConnection cnn = new MySqlConnection(acesso_bd.connectionString);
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

		// Token: 0x06000048 RID: 72 RVA: 0x00002EC0 File Offset: 0x000010C0
		public static bool inserir_logs(string txtselect, string tabela)
		{
			DataSet ds = new DataSet();
			bool temp = true;
			MySqlConnection cnn = new MySqlConnection(acesso_bd.connectionString);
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

		// Token: 0x06000049 RID: 73 RVA: 0x00002F74 File Offset: 0x00001174
		public static bool update_dados(string txtselect, string tabela)
		{
			DataSet ds = new DataSet();
			bool temp = true;
			MySqlConnection cnn = new MySqlConnection(acesso_bd.connectionString);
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

		// Token: 0x0400000B RID: 11
		private static string connectionString = "server=172.16.43.20;User Id=beetool;password=sip32;Persist Security Info=True;database=beetool";

		// Token: 0x0400000C RID: 12
		private static string connectionString_ocs = "server=172.16.43.20;User Id=beetool;password=sip32;Persist Security Info=True;database=ocsweb";
	}
}
