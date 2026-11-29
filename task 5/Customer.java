public class Customer{
	
	private int nid;
    private String name;
	SavingAccount sa;
	FixedAccount fa;
	
	public Customer(){}
	public Customer(int nid,String name,SavingAccount sa,FixedAccount fa){
		this.nid=nid;
		this.name=name;
		this.sa=sa;
		this.fa=fa;
	}
	
	public int getNid(){
		return nid;
	}
	public SavingAccount getSavingAccount(){
		return sa;
	}
	public FixedAccount getFixedAccount(){
		return fa;
	}
	public void showinfo(){
		System.out.println("");
		System.out.println("=========Account Information========");
		 System.out.println("Nid: "+nid);
		 System.out.println("Name: "+name);
		 System.out.println("Fixed account no: "+fa.getacno());
		 System.out.println("saving account Interest Rate: "+sa.getInterestRate());
		 System.out.println("SavingAccount no: "+sa.getacno());		 
		 System.out.println("FixedAccount tenure year: "+fa.getTenureYear());
		 
		 
	}
	
	
	
	
	
	
	
}