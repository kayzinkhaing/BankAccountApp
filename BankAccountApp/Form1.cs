using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace BankAccountApp
{
    public partial class Form1 : Form
    {
        private List<BankAccount> accounts = new List<BankAccount>();

        public Form1()
        {
            InitializeComponent();

            BankAccountGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            BankAccountGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            BankAccountGrid.MultiSelect = false;
        }

        private void CreateAccountBtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(OwnerTxt.Text))
            {
                MessageBox.Show("Please enter owner name.");
                return;
            }

            if (InterestRateNum.Value > 0)
            {
                var savings = new SavingsAccount(OwnerTxt.Text, InterestRateNum.Value);
                accounts.Add(savings);
            }
            else
            {
                var bank = new BankAccount(OwnerTxt.Text);
                accounts.Add(bank);
            }

            RefreshGrid();
            OwnerTxt.Text = string.Empty;
            InterestRateNum.Value = 0;
        }

        private void DepositBtn_Click(object sender, EventArgs e)
        {
            var account = GetSelectedAccount();
            if (account == null) return;

            if (AmountNum.Value <= 0)
            {
                MessageBox.Show("Please enter amount greater than zero.");
                return;
            }

            string message = account.Deposit(AmountNum.Value);
            RefreshGrid();
            MessageBox.Show(message);
            AmountNum.Value = 0;
        }

        private void WithdrawBtn_Click(object sender, EventArgs e)
        {
            var account = GetSelectedAccount();
            if (account == null) return;

            if (AmountNum.Value <= 0)
            {
                MessageBox.Show("Please enter amount greater than zero.");
                return;
            }

            string message = account.Withdraw(AmountNum.Value);
            RefreshGrid();
            MessageBox.Show(message);
            AmountNum.Value = 0;
        }

        private BankAccount? GetSelectedAccount()
        {
            if (BankAccountGrid.CurrentRow == null)
            {
                MessageBox.Show("Please select an account.");
                return null;
            }

            return BankAccountGrid.CurrentRow.DataBoundItem as BankAccount;
        }

        private void RefreshGrid()
        {
            BankAccountGrid.DataSource = null;
            BankAccountGrid.DataSource = accounts;

            // Make sure columns order: Owner, Account Number, Balance
            BankAccountGrid.Columns.Clear();
            BankAccountGrid.Columns.Add("Owner", "Owner");
            BankAccountGrid.Columns.Add("AccountNumber", "Account Number");
            BankAccountGrid.Columns.Add("Balance", "Balance");

            foreach (DataGridViewRow row in BankAccountGrid.Rows)
            {
                if (row.DataBoundItem is BankAccount account)
                {
                    row.Cells["Owner"].Value = account.DisplayName;
                    row.Cells["AccountNumber"].Value = account.AccountNumber;
                    row.Cells["Balance"].Value = account.Balance;
                }
            }
        }
    }
}