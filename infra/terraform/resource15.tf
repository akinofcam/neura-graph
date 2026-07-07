# Resource 15

resource "aws_instance" "resource_15" {
  ami           = var.ami_id
  instance_type = "t3.medium"

  tags = {
    Name = "resource-15"
  }
}
