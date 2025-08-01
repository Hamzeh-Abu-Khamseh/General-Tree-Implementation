using System;
using System.Security.Cryptography.X509Certificates;
using System.Collections.Generic;

namespace CompanyHierarchy
{

    public class TreeNode<T>
    {
        public T Value { get; set; }
        public List<TreeNode<T>> Children { get; set; }

        public TreeNode(T value)
        {
            Value = value;
            Children = new List<TreeNode<T>>();
        }
        public void AddChild(TreeNode<T> child)
        {
            Children.Add(child);
        }


    }
    public class Tree<T>
    {
        public TreeNode<T> Root { get; private set; }
        public Tree(T rootValue)
        {
            Root = new TreeNode<T>(rootValue);
        }

    }
    public class Program
    {
        public static void Main(string[] args)
        {
            //declaration of departments and Root node
            var companyTree = new Tree<string>("CEO");
            var Finance = new TreeNode<string>("CFO");
            var technology = new TreeNode<string>("CTO");
            var marketing = new TreeNode<string>("CMO");


            var developer = new TreeNode<string>("Software Engineer");
            //adding departments to the Root node (CEO);
            companyTree.Root.AddChild(Finance);
            companyTree.Root.AddChild(technology);
            companyTree.Root.AddChild(marketing);

            //Add Employees to Departments
            Finance.AddChild(new TreeNode<string>("Accountant"));
            Finance.AddChild(new TreeNode<string>("Financial Analyst"));
            technology.AddChild(new TreeNode<string>("Developer"));
            technology.AddChild(new TreeNode<string>("Data Scientist"));
            marketing.AddChild(new TreeNode<string>("Marketing Specialist"));

            PrintTree(companyTree.Root); // Call to print the hierarchy


            //traverse Tree and print the hierarchy

        }
        public static void PrintTree<T>(TreeNode<T> node, string indent = "")
        {
            Console.WriteLine(indent + node.Value);

            foreach(var child in node.Children)
            {
                PrintTree(child, indent + "  ");
            }
        }
    }
}