public class SavingAccount extends Account{
	
	private double interestRate;
	
	public SavingAccount(){}
	public SavingAccount(String accountNo,double balance,double interestRate ){
		super(accountNo,balance);
		this.interestRate=interestRate;
	}
	public void setInterestRate(double interestRate){
		this.interestRate=interestRate;
	}
	public double getInterestRate(){
		return interestRate;
	}
	public String getacno(){
	  return getAccountNo();
  }

	
	
	
	
	
	
	
	
	
	
	
	
}