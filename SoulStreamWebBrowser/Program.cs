using System;
using System.Drawing;
using System.Windows.Forms;

namespace SoulStreamWebBrowser
{

    public class SoulStreamWebBrowser: Form
    {
        //Create our UI components here
        //Create a textbox for URL input address 
        private TextBox addressBar;
        //Create a go button so users can click to navigate to the URL
        private Button goButton;
        //Create our main web browser window
        private WebBrowser webView;

        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            //This will start our web browser application
            Application.Run(new SoulStreamWebBrowser());
        }

        //This will be our constructor for the web browser
        public SoulStreamWebBrowser()
        {
            //Let's set the title of our main window
            this.Text = "Soul Stream Web Browser";

            //Let's set the size of our main window
            this.Size = new Size(800, 600);

            //Setup address bar
            // Create a new address bar where the user will type in the URL
            addressBar = new TextBox();
            // Place tge address bar at the top of our form.
            addressBar.Location = new Point(10, 10);
            addressBar.Width = 650;
            // Add default address, this is your home page for startup.
            addressBar.Text = "https://www.google.com";
            // Add our address bar to our controls list
            this.Controls.Add(addressBar);

            //Lets make a Go button for the user to click to navigate to the URL
            goButton = new Button();
            // Let's title the Go button
            goButton.Text = "Flow On";
            // Place our botton next to our address bar
            goButton.Location = new Point(670, 8);
            // Set the width of our button.
            goButton.Width = 100;
            //Lets load the page with the click of the button
            goButton.Click += new EventHandler(LoadPage);
            //Lets add the button we just build to our browser
            this.Controls.Add(goButton);

            //Set up our browser display area
            //initialize our display area
             webView = new WebBrowser();
            //Place the display area below the address bar and button
            webView.Location = new Point(10, 50);
            // set the size of our display area
            webView.Size = new Size(760, 500);
            // make sure the view anchors to our edge of the window
            webView.Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
            // Add the broswer area we just built to our main window
            this.Controls.Add(webView);
        }

        // Lets buikd the load function to load the URL when the button is clicked
        private void LoadPage(object sender, EventArgs e)
        {
            //Check if the address bar is empty
            if(addressBar.Text != String.Empty)

                //Navigate to the URL the user wants to go to
                webView.Navigate(addressBar.Text);
        }
    }



}