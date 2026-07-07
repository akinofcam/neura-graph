# Resource 18

resource "aws_instance" "resource_18" {
  ami           = var.ami_id
  instance_type = "t3.medium"

  tags = {
    Name = "resource-18"
  }
}
