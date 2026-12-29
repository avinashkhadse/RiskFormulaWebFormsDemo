<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="OddsCalculatorOld.aspx.cs" Inherits="VaryOddsWithRiskFormula.OddsCalculator" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Odds Calculator</title>
</head>
<body>
    <form id="form1" runat="server">
        <h2>Odds Percentage Calculator</h2>

        <!---------------- Decimal Input ---------------->
        <div>
            <h3>Enter Decimal Odds</h3>
            <asp:TextBox ID="txtDecimal" runat="server" OnTextChanged="txtDecimal_TextChanged"></asp:TextBox>
            <asp:Button ID="btnFromDecimal" runat="server" Text="Calculate"
                OnClick="btnFromDecimal_Click" />
        </div>
        <hr />

        <!---------------- American Input ---------------->
        <div>
            <h3>Enter American Odds</h3>
            <asp:TextBox ID="txtAmerican" runat="server" OnTextChanged="txtAmerican_TextChanged"></asp:TextBox>
            <asp:Button ID="btnFromAmerican" runat="server" Text="Calculate"
                OnClick="btnFromAmerican_Click" />
        </div>
        <hr />

        <!---------------- Percentage ---------------->
        <div>
            <h3>Enter Percentage</h3>
            <asp:TextBox ID="txtPercent" runat="server" OnTextChanged="txtPercent_TextChanged"></asp:TextBox>

            <asp:RadioButtonList ID="rblDirection" runat="server" OnSelectedIndexChanged="rblDirection_SelectedIndexChanged">
                <asp:ListItem Value="+" Selected="True">Increase</asp:ListItem>
                <asp:ListItem Value="-">Decrease</asp:ListItem>
            </asp:RadioButtonList>
        </div>
        <hr />

        <!---------------- Result ---------------->
        <h3>Result</h3>
        <b>Updated Decimal:</b>
        <asp:Label ID="lblDecimalResult" runat="server"></asp:Label>
        <br />

        <b>Updated American:</b>
        <asp:Label ID="lblAmericanResult" runat="server"></asp:Label>

    </form>
</body>
</html>

