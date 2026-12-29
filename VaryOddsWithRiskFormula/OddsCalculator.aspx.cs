using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace VaryOddsWithRiskFormula
{
    public partial class OddsCalculator1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void txtDecimal_TextChanged(object sender, EventArgs e)
        {

        }

        protected void txtAmerican_TextChanged(object sender, EventArgs e)
        {

        }

        protected void txtPercent_TextChanged(object sender, EventArgs e)
        {

        }

        protected void rblDirection_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void btnCalculate_Click(object sender, EventArgs e)
        {
            lblError.Text = "";
            lblDecimalResult.Text = "";
            lblAmericanResult.Text = "";

            // -------- VALIDATION --------
            if (string.IsNullOrWhiteSpace(txtPercent.Text))
            {
                lblError.Text = "Please enter percentage.";
                return;
            }

            bool hasDecimal = !string.IsNullOrWhiteSpace(txtDecimal.Text);
            bool hasAmerican = !string.IsNullOrWhiteSpace(txtAmerican.Text);

            if (!hasDecimal && !hasAmerican)
            {
                lblError.Text = "Please enter Decimal OR American odds.";
                return;
            }

            if (hasDecimal && hasAmerican)
            {
                lblError.Text = "Please enter only one (Decimal OR American).";
                return;
            }

            double perc;
            if (!double.TryParse(txtPercent.Text, out perc))
            {
                lblError.Text = "Invalid percentage.";
                return;
            }

            bool increase = rblDirection.SelectedValue == "+";
            double decimalOdds = 0;

            // -------- If Decimal Entered --------
            if (hasDecimal)
            {
                if (!double.TryParse(txtDecimal.Text, out decimalOdds))
                {
                    lblError.Text = "Invalid decimal odds.";
                    return;
                }
            }

            // -------- If American Entered --------
            if (hasAmerican)
            {
                double us;
                if (!double.TryParse(txtAmerican.Text, out us))
                {
                    lblError.Text = "Invalid American odds.";
                    return;
                }

                decimalOdds = AmericanToDecimal(us);
            }

            // APPLY LOGIC (same concept as SP)
            double updatedDecimal = ApplyPercentage(decimalOdds, perc, increase);

            lblDecimalResult.Text = updatedDecimal.ToString("0.00");
            lblAmericanResult.Text = DecimalToAmerican(updatedDecimal);
        }
        double ApplyPercentage(double price, double perc, bool increase)
        {
            if (price <= 1)
                return price;

            double factor = increase
                ? (1 + (Math.Abs(perc) / 100.0))
                : (1 - (Math.Abs(perc) / 100.0));

            double updated =
                1 + (100 /
                    ((100 / (price - 1)) * factor));

            if (updated < 1.01)
                updated = 1.01;

            return updated;
        }

        string DecimalToAmerican(double dec)
        {
            if (dec >= 2)
                return Math.Ceiling((dec - 1) * 100).ToString();

            return (-1 * Math.Ceiling(100 / (dec - 1))).ToString();
        }

        double AmericanToDecimal(double us)
        {
            if (us > 0)
                return (us / 100.0) + 1;

            return (100.0 / Math.Abs(us)) + 1;
        }
    }
}