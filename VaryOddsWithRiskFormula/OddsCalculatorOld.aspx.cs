using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace VaryOddsWithRiskFormula
{
    public partial class OddsCalculator : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void txtDecimal_TextChanged(object sender, EventArgs e)
        {

        }

        protected void btnFromDecimal_Click(object sender, EventArgs e)
        {
            double decimalOdds = Convert.ToDouble(txtDecimal.Text);
            double perc = Convert.ToDouble(txtPercent.Text);

            bool increase = rblDirection.SelectedValue == "+";

            double updatedDecimal = ApplyPercentage(decimalOdds, perc, increase);

            lblDecimalResult.Text = updatedDecimal.ToString("0.00");
            lblAmericanResult.Text = DecimalToAmerican(updatedDecimal);
        }

        protected void txtAmerican_TextChanged(object sender, EventArgs e)
        {

        }

        protected void btnFromAmerican_Click(object sender, EventArgs e)
        {
            double americanOdds = Convert.ToDouble(txtAmerican.Text);
            double decimalOdds = AmericanToDecimal(americanOdds);

            double perc = Convert.ToDouble(txtPercent.Text);
            bool increase = rblDirection.SelectedValue == "+";

            double updatedDecimal = ApplyPercentage(decimalOdds, perc, increase);

            lblDecimalResult.Text = updatedDecimal.ToString("0.00");
            lblAmericanResult.Text = DecimalToAmerican(updatedDecimal);
        }

        protected void txtPercent_TextChanged(object sender, EventArgs e)
        {

        }

        protected void rblDirection_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        //------------------ Percentage Logic (same concept as SP) ------------------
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

        //------------------ Decimal → American ------------------
        string DecimalToAmerican(double dec)
        {
            if (dec >= 2)
                return Math.Ceiling((dec - 1) * 100).ToString();

            return (-1 * Math.Ceiling(100 / (dec - 1))).ToString();
        }

        //------------------ American → Decimal ------------------
        double AmericanToDecimal(double us)
        {
            if (us > 0)
                return (us / 100.0) + 1;

            return (100.0 / Math.Abs(us)) + 1;
        }
    }
}