using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SimpleCalculator
{
    public partial class Main : Form
    {
        float orgTypingLabelTextSize;
        float scale = 1.25f;

        class Equation
        {
            class Bracket
            {
                public int open;
                public int close;
                public int depth;

                public Bracket(int open, int close, int depth)
                {
                    this.open = open;
                    this.close = close;
                    this.depth = depth;
                }
            };

            bool resultCalculated = false;
            double result = 0;
            const string allOpsStr = "x/+-";
            const string bracketsStr = "()";
            enum Operator : int{  Add=(int)'+' , Substract=(int)'-' , Multiply=(int)'x', Devision = (int)'/' };
            List<string> tokens = new List<string>();
            List<int> tokensMask = new List<int>();

            bool isNum(string num_to_check)
            {
                return double.TryParse(num_to_check, out _);
            }

            void tokenization(string source)
            {
                int leftBrckt = 0;
                int rightBrckt = 0;

                foreach (char ch in source)
                {
                    if (ch == '(') leftBrckt++;
                    if (ch == ')') rightBrckt++;
                }

                if (leftBrckt > rightBrckt)
                    source += new string(')',leftBrckt-rightBrckt);
                else if (rightBrckt > leftBrckt)
                    source = new string('(',rightBrckt-leftBrckt) + source;

                bool addingNum = false;
                string numberBuffer = "";

                foreach (char c in source)
                {
                    if (char.IsDigit(c) || c =='.')
                    {
                        if (!addingNum)
                        {
                            numberBuffer = "";
                            addingNum = true;
                        }
                        numberBuffer += c;
                    }
                    else
                    {
                        if (addingNum)
                        {
                            addingNum = false;
                            if (tokens.Count() > 0 && tokens.Last() == ")")
                                tokens.Add("x");
                            tokens.Add(numberBuffer);
                        }
                        if (allOpsStr.Contains(c) || bracketsStr.Contains(c))
                            if (c == '(' && tokens.Count() > 0 && (isNum(tokens.Last()) || tokens.Last()==")"))
                                tokens.Add("x");
                            tokens.Add(c.ToString());
                    }
                }
                
                if (addingNum)
                {
                    if (tokens.Count() > 0 && tokens.Last() == ")")
                        tokens.Add("x");
                    tokens.Add(numberBuffer);
                }


                while (tokens.Count() > 0 && allOpsStr.Contains(tokens.Last()))
                    tokens.RemoveAt(tokens.Count() - 1);
            }

            public Equation(string source)
            {
                tokenization(source);
                for (int i = 0; i < tokens.Count(); i++)
                {
                    tokensMask.Add(1);
                }
            }

            public static bool isOp(char ch)
            {
                return allOpsStr.Contains(ch);
            }

            static double calculateTwoNumbers(double a, double b , Operator op)
            {
                switch (op)
                {
                    case Operator.Add :
                        return a + b;
                    case Operator.Multiply:
                        return a * b;
                    case Operator.Substract:
                        return a - b;
                    case Operator.Devision:
                        return a / b;
                }
                return 0;
            }

            List<Bracket> mergeSortDecending(List<Bracket> brackets)
            {
                if (brackets.Count() <= 1)
                    return brackets;

                int mid = brackets.Count() / 2;
                List<Bracket> left = mergeSortDecending(brackets.GetRange(0, mid));
                List<Bracket> right = mergeSortDecending(brackets.GetRange(mid,brackets.Count()-mid));

                return merge(left, right);
            }

            List<Bracket> merge(List<Bracket> left, List<Bracket> right)
            {
                List<Bracket> result = new List<Bracket>();
                int leftCursor = 0, rightCursor = 0;

                while (leftCursor < left.Count() && rightCursor < right.Count())
                {
                    if (left[leftCursor].depth >= right[rightCursor].depth)
                    {
                        result.Add(left[leftCursor]);
                        leftCursor++;
                    }
                    else
                    {
                        result.Add(right[rightCursor]);
                        rightCursor++;
                    }
                }

                while (leftCursor < left.Count())  result.Add(left[leftCursor++]);
                while (rightCursor < right.Count())  result.Add(right[rightCursor++]);

                return result;
            }

            List<Bracket> getBracketsOrdredByDepth(List<string> list)
            {
                Stack<Bracket> brackets = new Stack<Bracket>();
                List <Bracket> closedBrackets = new List<Bracket>();
                int depth = 0;

                for (int i = 0; i < list.Count(); i++)
                {
                    if (list[i] == "(")
                    {
                        depth++;
                        brackets.Push(new Bracket(i,0,depth));
                    }
                    else if (list[i] == ")")
                    {
                        brackets.Peek().close = i;
                        closedBrackets.Add(brackets.Peek());
                        brackets.Pop();
                        depth--;
                    }
                }

                return mergeSortDecending(closedBrackets);
            }

            Operator toOp(string str)
            {
                return (Operator)(int)str[0];
            }

            int getClosedActiveToken(int dire , int tokenIndex)
            {
                int i = tokenIndex+dire;
                while (tokensMask[i] == 0)
                {
                    i += dire;
                }
                return i;
            }

            string calculateExpression(int start, int end, List<string> tokens)
            {
                for (int i = 0; i < allOpsStr.Length; i++)
                {
                    for (int j = start; j <= end; j++)
                    {
                        if (tokensMask[j] == 0)
                            continue;
                        if (tokens[j][0] == allOpsStr[i])
                        {
                            int left = getClosedActiveToken(-1, j);
                            int right = getClosedActiveToken(1, j);
                            tokens[left] = Convert.ToString(calculateTwoNumbers(Convert.ToDouble(tokens[left]), Convert.ToDouble(tokens[right]), toOp(tokens[j])));
                            tokensMask[j] = 0;
                            tokensMask[right] = 0;
                        }
                    }
                }
                return tokens[start];
            }

            double calculate()
            {
                List<Bracket> brackets = getBracketsOrdredByDepth(tokens);

                foreach (Bracket bracket in brackets)
                {
                    tokens[bracket.open] = calculateExpression(bracket.open + 1, bracket.close - 1,tokens);
                    for (int i = bracket.open + 1; i <= bracket.close; i++)
                        tokensMask[i] = 0;
                }
                return Convert.ToDouble(calculateExpression(0,tokens.Count()-1,tokens));
            }

            public double getResult()
            {
                if (!resultCalculated)
                {
                    result = calculate();
                    resultCalculated = true;
                }
                return result;
            }

        };

        public Main()
        {
            InitializeComponent();
            orgTypingLabelTextSize = TypingLabel.Font.Size;
        }

        int clamp(int val, int min, int max)
        {
            if (val > max) return max;
            if (val < min) return min;
            return val;
        }

        public string replaceInStr(string s, int start, int end, string replaceBy)
        {
            if (end < start) return s;
            start = clamp(start, 0, s.Length - 1);
            end = clamp(end, start, s.Length - 1);

            return s.Substring(0, start) + replaceBy + (end < s.Length - 1 ? s.Substring(end+1) : "" );
        }

        public int countChInStr(string str, char ch)
        {
            int counter = 0;
            foreach (char cha in str)
                if (cha == ch)
                    counter++;
            return counter;
        }

        double calculateResult()
        {
            Equation eq = new Equation(TypingLabel.Text);
            return eq.getResult();
        }

        bool isLastOperator()
        {
            return TypingLabel.Text.Length > 0 ? Equation.isOp(TypingLabel.Text.Last()) : false;
        }

        bool isValideToAddOperator()
        {
            if (TypingLabel.Text.Length < 0)
                return false;
            return !isLastOperator() && TypingLabel.Text.Length > 0;
        }

        private void numberBtn_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            TypingLabel.Text += btn.Text;
        }

        private void resultBtn_Click(object sender, EventArgs e)
        {
            ResultLabel.Text = Convert.ToString(calculateResult());
        }

        private void operatorBtn_Click(object sender, EventArgs e)
        {
            if (!isValideToAddOperator())
                return;
            Button operatorBtn = sender as Button;
            TypingLabel.Text += operatorBtn.Text;
        }

        private void deleteBtn_Click(object sender, EventArgs e)
        {
            if (TypingLabel.Text.Length > 0)
                TypingLabel.Text = TypingLabel.Text.Remove(TypingLabel.Text.Length - 1);
        }

        private void clearBtn_Click(object sender, EventArgs e)
        {
            if (TypingLabel.Text.Length > 0)
                TypingLabel.Text = "";
        }

        private void TypingLabel_TextChanged(object sender, EventArgs e)
        {
            if (TypingLabel.Text.Length == 0)
            {
                TypingLabel.Font = new Font(TypingLabel.Font.FontFamily, orgTypingLabelTextSize, TypingLabel.Font.Style);
                return;
            }

            Size textSize = TextRenderer.MeasureText(TypingLabel.Text, TypingLabel.Font);
            if (textSize.Width > TypingLabel.Width)
                TypingLabel.Font = new Font(TypingLabel.Font.FontFamily, TypingLabel.Font.Size / scale, TypingLabel.Font.Style);
            else if (TypingLabel.Width > textSize.Width*scale && TypingLabel.Height > textSize.Height * scale)
                TypingLabel.Font = new Font(TypingLabel.Font.FontFamily, TypingLabel.Font.Size * scale, TypingLabel.Font.Style);
        }
    }
}
