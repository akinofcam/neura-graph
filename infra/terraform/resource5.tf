# Resource 5

resource "aws_instance" "resource_5" {
  ami           = var.ami_id
  instance_type = "t3.medium"

  tags = {
    Name = "resource-5"
  }
}
