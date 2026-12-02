public class Test {
	public static void main(String[]args){
		SavingAccount s1=new SavingAccount("22493903",5000.0,0.1);
		FixedAccount f1=new FixedAccount("22-587-3",4000.0,5);
		Customer c1=new Customer(2248,"Nishad",s1,f1);
		c1.showinfo();
		 
	    SavingAccount s2=new SavingAccount("23576436",45000.0,0.5);
		FixedAccount f2=new FixedAccount("22-997-3",95000.0,5);	
		Customer c2=new Customer(8748,"Habibur",s2,f2);
		c2.showinfo();
		
		
		
		
		
		
		
		
		
		
		
		
		
		
		
		
		
		
		
		
		
		
		
		
	}
}