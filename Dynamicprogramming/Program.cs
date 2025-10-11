using System;
using DynamicProgrammingApp.Controller;
using DynamicProgrammingApp.View;

namespace DynamicProgrammingApp
{
	class Program
	{
		static void Main(string[] args)
		{
			DPController controller = new DPController();
			controller.LoadData("election.csv");
			ConsoleView view = new ConsoleView(controller);
			view.DisplayMenu();
		}
	}
}
